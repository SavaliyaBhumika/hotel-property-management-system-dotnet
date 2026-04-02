let baseURL = getBaseURL();
let tokenvalue = getToken();
BindSkeleton('line', $("#categorytable").parent());
BindSkeleton('line', $("#ProjectTermtable").parent());
//$(document).ready(function () {
$(window).on('load', function () {
    let input = {
        //CompanyID: 'c64492ec-b9ff-11eb-9273-1866da8a03e9',
        PageNum: 1,
        PageSize: 100
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${baseURL}/ProjectTermCategory/GetProjectTermCategoryList`,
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
                RemoveSkeleton($("#categorytable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {
                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-new-button"onclick="openModal(\'' + '' + '\',\'' + true + '\',\'' + data.data[key].termCategoryID + '\')"><i class="fas fa-plus-circle green-color"></i></a>';

                        dataArray.push({ "termCategoryID": data.data[key].termCategoryID, "categoryName": data.data[key].categoryName, "Action": ActionToAppend });

                    }

                    $('#categorytable').DataTable({
                        data: dataArray,
                        columns: [
                            {
                                "data": "termCategoryID",
                                visible: false
                            },
                            { "data": "categoryName" },
                            //{ "data": "termName" },
                            {
                                "data": "Action",
                                orderable: false
                            }
                        ],
                        "ordering": false,
                        "bDestroy": false,
                        "paging": false,
                        "searching": true,
                        "bPaginate": false
                    });
                }
                else {
                    $('#categorytable').hide();

                    $('#norecoadpage1').removeClass('hide');
                }

                let termCategoryID = data.data[0].termCategoryID;
                let termCategoryName = data.data[0].categoryName;
                $("#TermCategoryID").val(termCategoryID);
                $("#categoryHeader").text(termCategoryName);
                listofproject(termCategoryID);

                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'ProjectTermCategory',
                    OperationType_Term: 'SELECT',
                    EntityName: 'con_termcategory',
                    APIName: `${baseURL}/ProjectTermCategory/GetProjectTermCategoryList`,
                    MethodName: 'con_ProjectTermCategory_GetList',
                    Narration: 'Get List of ProjectTermCategory'
                }
                actionLog(actionLogData);
            }


        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#categorytable").parent());
        }
    });



    //$("#categorytable").on("click", "tr", function () {

    //    let employeetable = $('#categorytable').dataTable();
    //    let rowdata = employeetable.fnGetData($(this).closest("tr"));
    //    let termCategoryID = rowdata["termCategoryID"];
    //    let termCategoryName = rowdata["categoryName"];
    //    $("#TermCategoryID").val(termCategoryID);
    //    $("#categoryHeader").text(termCategoryName);
    //    listofproject(termCategoryID);
    //});
});

$("#categorytable").on("click", "tr", function () {
        let employeetable = $('#categorytable').dataTable();
        let rowdata = employeetable.fnGetData($(this).closest("tr"));
        let termCategoryID = rowdata["termCategoryID"];
        let termCategoryName = rowdata["categoryName"];
        $("#TermCategoryID").val(termCategoryID);
        $("#categoryHeader").text(termCategoryName);
        listofproject(termCategoryID);
    });

function listofproject(termCategoryID) {
    BindSkeleton('line', $("#ProjectTermtable").parent());
    //$('#ProjectTermtable').DataTable().clear().destroy();
    let data = {
        CompanyID: getEncryptedCompanyID(),
        //CompanyID: 'c64492ec-b9ff-11eb-9273-1866da8a03e9',
        TermCategoryID: termCategoryID,
        PageNum: 1,
        PageSize: 100
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/ProjectTerm/GetProjectTermList`,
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
                RemoveSkeleton($("#ProjectTermtable").parent());
                $('#ProjectTermtable').DataTable().clear().destroy();
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {
                        $('#ProjectTermtable').show();
                        $('#norecoadpage').addClass('hide');

                        var ActionToAppend = "";

                        if (data.data[key].isDefault != true) {
                            ActionToAppend += '<a class="btn table-btns table-update-button"onclick="openModal(\'' + data.data[key].termID + '\',\'' + false + '\',\'' + data.data[key].termCategoryID + '\')"><i class="btn-xs fa fa-pencil padding0"></i></a><a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + '  onclick="DeletetermID( event  ,\'' + data.data[key].termID + '\',\'' + data.data[key].termName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a>';
                        }

                        dataArray.push({ "termID": data.data[key].termID, "termCode": data.data[key].termCode, "termName": data.data[key].termName, "Action": ActionToAppend });


                    }
                    $('#ProjectTermtable').DataTable({
                        data: dataArray,
                        columns: [
                            {
                                "data": "termID",
                                "visible": false
                            },

                            { "data": "termCode" },
                            { "data": "termName" },


                            {
                                "data": "Action",
                                className: "text-align-right",
                                orderable: false
                            }
                        ],
                        retrieve: true,
                    });
                }
                else {
                    $('#ProjectTermtable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'ProjectTerm',
                    OperationType_Term: 'SELECT',
                    EntityName: 'con_term',
                    APIName: `${baseURL}/ProjectTerm/GetProjectTermList`,
                    MethodName: 'con_Term_GetList',
                    Narration: 'Get List of ProjectTerm'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}
//function Editteamdata(termID) {
//    let TermCategoryID = $("#TermCategoryID").val();
//    let url = `../InfillSetup/Editeteam?TermID=${TermID}&TermCategoryID=${TermCategoryID}`;
//    window.location.href = url;
//}

//function EditeProjectTerm(termID) {
//    var CompanyID = getEncryptedCompanyID();
//    // var PropertyID = gePropertyID();
//    window.location.href = `/../InfillSetup/InfillSetupEdit?${$.param({ "termID": termID, "CompanyID": CompanyID })}`;
//}

//function DeletetermID(termID, updateLog) {
//    let data = {
//        termID: termID,
//        updateLog: updateLog,
//    }
//    $.ajax({
//        type: "GET",
//        url: `${baseURL}/ProjectTerm/DeleteProjectTerm?${$.param({ "termID": termID, "updateLog": updateLog })}`,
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
//            notify("error", "Error", response.message);
//        }
//    });
//}


function DeletetermID(e, termID, termName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + termName + "</b> ?",
        showCloseButton: true,
        showCancelButton: true,
        focusConfirm: false,
        focusCancel: false,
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
            if (termID != null && termID != undefined && termID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/ProjectTerm/DeleteProjectTerm?${$.param({ "termID": termID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#ProjectTermtable").parent());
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
                                    AssociationID: termID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'ProjectTerm',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'con_term',
                                    APIName: `${baseURL}/ProjectTerm/DeleteProjectTerm`,
                                    MethodName: 'con_Term_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'termName ' + termName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#ProjectTermtable").parent());
                                $('#ProjectTermtable').DataTable().clear().destroy();
                                listofproject($("#TermCategoryID").val());
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#ProjectTermtable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#ProjectTermtable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

//function Createterm(TermCategoryID) {
//    let url = `/../InfillSetup/InfillSetupCreate?TermCategoryID=${TermCategoryID}`;
//    window.location.href = url;
//}


function openModal(termID, isNew, termCategoryID) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'termID': termID,
        'isNew': isNew,
        'termCategoryId': termCategoryID
    };
    //showLoader();
    if (termID != '') {
        BindSkeleton('line', $("#ProjectTermtable").parent());
    }
    else {
        BindSkeleton('line', $("#categorytable").parent());
    }
    $.ajax({
        type: "POST",
        url: '/InfillSetup/AddInfillSetup',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmTerm").removeData('validator');
            $("#frmTerm").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmTerm");
            if (isNew == 'true') {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            if (termID != '') {
                RemoveSkeleton($("#ProjectTermtable").parent());
            }
            else {
                RemoveSkeleton($("#categorytable").parent());
            }
        },
        error: function () {
            notify("error", "Error", "Contail Load Fail");
            //hideLoader();
            if (termID != '') {
                RemoveSkeleton($("#ProjectTermtable").parent());
            }
            else {
                RemoveSkeleton($("#categorytable").parent());
            }
        }
    });
}
function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submit() {
    let data = $("#frmTerm").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmTerm'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let TermID = $("#TermID").val();

    if ($("#frmTerm").valid()) {
        if (TermID == null || TermID == '') {

            BindSkeleton('line', $("#ProjectTermtable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/ProjectTerm/InsertProjectTerm`,
                //url: `${baseURL}/Department/InsertDepartment`,
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                // contentType: "application/json;charset=utf-8",
                dataType: 'json',
                //contentType: 'application/json',baseURL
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
                            AssociationType_Term: 'ProjectTerm',
                            OperationType_Term: 'INSERT',
                            EntityName: 'con_term',
                            APIName: `${baseURL}/ProjectTerm/InsertProjectTerm`,
                            MethodName: 'con_Term_Insert',
                            NewJSON: json,
                            Narration: 'Term ' + $("#TermID").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");
                        closeModal();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#ProjectTermtable").parent());
                        $('#ProjectTermtable').DataTable().clear().destroy();
                        listofproject($("#TermCategoryID").val());
                        //hideLoader();
                    }
                    else {
                        //hideLoader();
                        RemoveSkeleton($("#ProjectTermtable").parent());
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#ProjectTermtable").parent());
                    hideSpinner("#btn_save");
                    //hideLoader();
                }
            });
        }
        else {
            BindSkeleton('line', $("#ProjectTermtable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/ProjectTerm/UpdateProjectTerm`,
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
                            AssociationID: $("#TermID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'ProjectTerm',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'con_term',
                            APIName: `${baseURL}/ProjectTerm/UpdateProjectTerm`,
                            MethodName: 'con_Term_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Term ' + $("#TermID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");
                        closeModal();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#ProjectTermtable").parent());
                        $('#ProjectTermtable').DataTable().clear().destroy();
                        listofproject($("#TermCategoryID").val());
                        //hideLoader();
                    }
                    else {
                        if (res.statusValueCode != 1) {
                            
                            errorMeassgaeAlert(TermID, res.message);
                        }
                        else {
                            //hideLoader();
                            RemoveSkeleton($("#ProjectTermtable").parent());
                            notify("error", "Error", res.message);
                            hideSpinner("#btn_save");
                        }
                    }

                },
                error: function () {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#ProjectTermtable").parent());
                    hideSpinner("#btn_save");
                    //hideLoader();
                }
            });
        }
    }

}
function errorMeassgaeAlert(TermID, message) {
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
            openModal(TermID, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#ProjectTermtable").parent());
            $('#ProjectTermtable').DataTable().clear().destroy();
            listofproject($("#TermCategoryID").val());
        }
    });
}