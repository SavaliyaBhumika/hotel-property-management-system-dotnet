let baseURL = getBaseURL();
let tokenvalue = getToken();
$(window).on('load', function () {
    //PropertyList();
    EmailConfigList();
});

function EmailConfigList() {
    BindSkeleton('line', $("#EmailConfigDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PageNum: 1,
        PageSize: 10
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/EmailConfig/GetEmailConfigList`,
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
                RemoveSkeleton($("#EmailConfigDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].eMailAccountID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + '  onclick="DeleteEmailConfig(event  ,\'' + data.data[key].eMailAccountID + '\',\'' + data.data[key].eMail + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a> ';
                        dataArray.push({ "eMail": data.data[key].eMail, "userName": data.data[key].userName, "outgoingMailServer": data.data[key].outgoingMailServer, "portNo": data.data[key].portNo, "Action": ActionToAppend });

                    }
                    $('#EmailConfigDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "eMail" },
                            { "data": "userName" },
                            { "data": "outgoingMailServer" },
                            { "data": "portNo" },
                            {
                                "data": "Action",
                                className: "text-align-right",
                                ////className: "dt-center editor-edit",
                                //defaultContent: '<a class="btn btn-primary pull-right" onclick = openModal("' + data.companyID + '","' + data.eMailTemplateID +'")>Update</a> <a class="btn btn-danger pull-right">Delete</a> ',
                                orderable: false
                            }
                        ],
                        retrieve: true
                    });
                }
                else {
                    $('#EmailConfigDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'EmailConfig',
                    OperationType_Term: 'SELECT',
                    EntityName: 'con_emailconfig',
                    APIName: `${baseURL}/EmailConfig/GetEmailConfigList`,
                    MethodName: 'con_EmailConfig_GetList',
                    Narration: 'Get List of EmailConfig'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#EmailConfigDatatable").parent());
        }
    });
}

function openModal(eMailConfigID, isNew) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'emailConfigId': eMailConfigID,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#EmailConfigDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/EmailConfig/EmailConfigCreate',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmEmail").removeData('validator');
            $("#frmEmail").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmEmail");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#EmailConfigDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Contail Load Fail");
            //hideLoader();
            RemoveSkeleton($("#EmailConfigDatatable").parent());
        }
    });
}

function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitEmailConfig() {
    let data = $("#frmEmail").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmEmail'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let emailAccountiD = $("#EMailAccountID").val();
    //data.push('CompanyID': getEncryptedCompanyID());
    if ($("#frmEmail").valid()) {
        if (emailAccountiD == null || emailAccountiD == '') {
            BindSkeleton('line', $("#EmailConfigDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/EmailConfig/InsertEmailConfig`,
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
                            AssociationID: res.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'EmailConfig',
                            OperationType_Term: 'INSERT',
                            EntityName: 'con_emailconfig',
                            APIName: `${baseURL}/EmailConfig/InsertEmailConfig`,
                            MethodName: 'con_EmailConfig_Insert',
                            NewJSON: json,
                            Narration: 'EMailAccount ' + $("#EMailAccountID").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");
                        closeModal();
                        //window.location.reload();
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#EmailConfigDatatable").parent());
                        $('#EmailConfigDatatable').DataTable().clear().destroy();
                        EmailConfigList();
                    }
                    else {
                        //hideLoader();
                        RemoveSkeleton($("#EmailConfigDatatable").parent());
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#EmailConfigDatatable").parent());
                    hideSpinner("#btn_save");
                    //hideLoader();
                }
            });
        }
        else {
            BindSkeleton('line', $("#EmailConfigDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/EmailConfig/UpdateEmailConfig`,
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
                            AssociationID: $("#EMailAccountID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'EmailConfig',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'con_emailconfig',
                            APIName: `${baseURL}/EmailConfig/UpdateEmailConfig`,
                            MethodName: 'con_EmailConfig_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'EMailAccount ' + $("#EMailAccountID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");
                        closeModal();
                        //window.location.reload();
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#EmailConfigDatatable").parent());
                        $('#EmailConfigDatatable').DataTable().clear().destroy();
                        EmailConfigList();
                    }
                    else {
                        //hideLoader();
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(emailAccountiD, res.message);
                        }
                        else {
                            RemoveSkeleton($("#EmailConfigDatatable").parent());
                            notify("error", "Error", res.message);
                            hideSpinner("#btn_save");
                        }
                        //RemoveSkeleton($("#EmailConfigDatatable").parent());
                        //notify("error", "Error", res.message);
                    }

                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#EmailConfigDatatable").parent());
                    hideSpinner("#btn_save");
                    //hideLoader();
                }
            });
        }
    }

}

function errorMeassgaeAlert(emailAccountiD, message) {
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
            openModal(emailAccountiD, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#EmailConfigDatatable").parent());
            $('#EmailConfigDatatable').DataTable().clear().destroy();
            EmailConfigList();
        }
    });
}

function DeleteEmailConfig(e, emailAccountId, emailName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + emailName + "</b> ?",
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
            if (emailAccountId != null && emailAccountId != undefined && emailAccountId != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/EmailConfig/DeleteEmailConfig?${$.param({ "emailAccountId": emailAccountId, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#EmailConfigDatatable").parent());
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
                                    AssociationID: emailAccountId,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'EmailConfig',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'con_emailconfig',
                                    APIName: `${baseURL}/EmailConfig/DeleteEmailConfig`,
                                    MethodName: 'con_EmailConfig_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'emailAccount ' + emailAccountId + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#EmailConfigDatatable").parent());
                                $('#EmailConfigDatatable').DataTable().clear().destroy();
                                EmailConfigList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#EmailConfigDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#EmailConfigDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}