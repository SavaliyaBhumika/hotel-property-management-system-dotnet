let baseURL = getBaseURL();
let tokenvalue = getToken();
$(window).on('load', function () {
    ScriptList();
});

function ScriptList() {
    BindSkeleton('line', $("#ScriptDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        SOPType_Term: 'SCRIPT',
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/SOP/GetSOPList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else {
                RemoveSkeleton($("#ScriptDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        if (data.data[key].isDefault != true) {
                            ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].sopid + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key].trim) + '  onclick="DeleteSOP(event  ,\'' + data.data[key].sopid + '\',\'' + data.data[key].sopName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/
                        }
                        dataArray.push({ "SOPName": data.data[key].sopName, "Module_Term": data.data[key].module_Term, "Action": ActionToAppend });

                    }

                    $('#ScriptDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "SOPName" },
                            {
                                "data": "Module_Term",
                                className: "type-width",
                            },
                            {
                                "data": "Action",
                                className: "text-align-right",
                                //defaultContent: '<a class="btn btn-primary pull-right" onclick = openModal("' + data.companyID + '","' + data.eMailTemplateID +'")>Update</a> <a class="btn btn-danger pull-right">Delete</a> ',
                                orderable: false
                            }
                        ],
                        retrieve: true
                    });
                }
                else {
                    $('#ScriptDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'Script',
                    OperationType_Term: 'SELECT',
                    EntityName: 'con_sop',
                    APIName: `${baseURL}/SOP/GetSOPList`,
                    MethodName: 'con_sop_GetList',
                    Narration: 'Get List of Script'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#ScriptDatatable").parent());
        }
    });
}
//$("#Module_Term").change(function () {
//    alert("The text has been changed.");
//});

function fillMenuList() {
    let moduleName = $('#Module_Term').val();
    let CompanyID = getEncryptedCompanyID();
    $('#MenuName').empty();
    $.ajax({
        type: "POST",
        url: `${baseURL}/Rights/GetMenuList?${$.param({ "CompanyID": CompanyID, "ModuleName": moduleName })}`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#MenuName').append('<option>Select Menu Title</option>');
            $.each(data.data, function (index, item) {
                $('#MenuName').append(`<option value="${data.data[index].menuName}">
                                           ${data.data[index].menuName}
                                      </option>`);
            });
        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
        }
    });
}

//function DeleteSOP(SOPId, updateLog) {

//    $.ajax({
//        type: "GET",
//        url: `${baseURL}/SOP/DeleteSOP?${$.param({ "SOPID": SOPId, "updateLog": updateLog })}`,
//        contentType: "application/json;charset=utf-8",
//        dataType: "json",
//        headers: {
//            'Authorization': 'Bearer ' + tokenvalue
//        },
//        success: function (data) {
//            window.location.reload();
//            notify("success", "Success", data.message);
//        },
//        error: function (response) {
//            //toastr.error('Error', response);
//            notify("error", "Error", response.message);
//        }
//    });
//}


function DeleteSOP(e, SOPId, sopName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + sopName + "</b> ?",
        showCloseButton: true,
        showCancelButton: true,
        focusConfirm: false,
        confirmButtonText: "Yes",
        confirmButtonAriaLabel: "Thumbs up, great!",
        cancelButtonText: "Cancel",
        cancelButtonAriaLabel: "No",
        iconColor: '#eb090b',
        customClass: {
            confirmButton: 'swal2-deny' //insert class here
        }
    }).then((result) => {
        if (result.isConfirmed) {
            if (SOPId != null && SOPId != undefined && SOPId != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/SOP/DeleteSOP?${$.param({ "SOPID": SOPId, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#ScriptDatatable").parent());
                    },
                    headers: {
                        'Authorization': 'Bearer ' + tokenvalue
                    },
                    success: function (res) {
                        if (res.statusCode == 401) {
                            UnAuthorized();
                        }
                        else {
                            if (res.success) {
                                notify("success", "Success", res.message);
                                let actionLogData = {
                                    CompanyID: getEncryptedCompanyID(),
                                    PropertyID: gePropertyID(),
                                    AssociationID: SOPId,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'Script',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'con_sop',
                                    APIName: `${baseURL}/SOP/DeleteSOP`,
                                    MethodName: 'con_sop_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'sopName ' + sopName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#ScriptDatatable").parent());
                                $('#ScriptDatatable').DataTable().clear().destroy();
                                ScriptList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#ScriptDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#ScriptDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function openModal(SOPid, isNew) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'SOPId': SOPid,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#ScriptDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/ScriptSetup/AddScriptSetup',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmScript").removeData('validator');
            $("#frmScript").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmScript");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#ScriptDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Contain Load Fail");
            RemoveSkeleton($("#ScriptDatatable").parent());
            //hideLoader();
        }
    });
}
function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitScript(isSaveNew) {
    var ckValue = CKEDITOR.instances.FullDescription.getData();
    $("#SOPDetail").val(ckValue);
    $("#SOPType_Term").val('SCRIPT');
    let data = $("#frmScript").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmScript'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let SOPID = $("#SOPID").val();
    if ($("#frmScript").valid()) {
        if (SOPID == null || SOPID == '') {

            BindSkeleton('line', $("#ScriptDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/SOP/InsertSOP`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSpinner("#btn_save");
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: res.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Script',
                            OperationType_Term: 'INSERT',
                            EntityName: 'con_sop',
                            APIName: `${baseURL}/SOP/InsertSOP`,
                            MethodName: 'con_sop_Insert',
                            NewJSON: json,
                            Narration: 'Script ' + $("#SOPID").val() + ' is Inserted'
                        }
                        actionLog(actionData);

                        hideSpinner("#btn_save");

                        closeModal();
                        //window.location.reload();
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#ScriptDatatable").parent());
                        $('#ScriptDatatable').DataTable().clear().destroy();
                        ScriptList();
                    }

                },
                error: function (response) {
                    //hideLoader();
                    RemoveSkeleton($("#ScriptDatatable").parent());
                    notify("error", "Error", response.message);
                    hideSpinner("#btn_save");
                }
            });
        }
        else {

            BindSkeleton('line', $("#ScriptDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/SOP/UpdateSOP`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSpinner("#btn_save");
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#SOPID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Script',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'con_sop',
                            APIName: `${baseURL}/SOP/UpdateSOP`,
                            MethodName: 'con_sop_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Script ' + $("#SOPID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");

                        closeModal();
                        //window.location.reload();
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#ScriptDatatable").parent());
                        $('#ScriptDatatable').DataTable().clear().destroy();
                        ScriptList();

                    }
                    else {
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(SOPID, res.message);
                        }
                        else {
                            RemoveSkeleton($("#ScriptDatatable").parent());
                            notify("error", "Error", res.message);
                            hideSpinner("#btn_save");
                        }
                    }

                },
                error: function (response) {
                    //hideLoader();
                    RemoveSkeleton($("#ScriptDatatable").parent());
                    notify("error", "Error", response.message);
                    hideSpinner("#btn_save");
                }
            });
        }
    }

}

function errorMeassgaeAlert(SOPID, message) {
    Swal.fire({
        title: "<strong> Alert ?  </strong>",
        icon: "warning",
        html: message,
        showCloseButton: true,
        showCancelButton: true,
        focusConfirm: false,
        confirmButtonText: "Reload",
        confirmButtonAriaLabel: "Thumbs up, great!",
        cancelButtonText: "Cancel",
        cancelButtonAriaLabel: "No",
        iconColor: '#eb090b',
        customClass: {
            confirmButton: 'swal2-deny' //insert class here
        }
    }).then((result) => {
        if (result.isConfirmed) {
            openModal(SOPID, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#ScriptDatatable").parent());
            $('#ScriptDatatable').DataTable().clear().destroy();
            ScriptList();
        }
    });
}