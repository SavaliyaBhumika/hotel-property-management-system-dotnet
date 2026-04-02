let baseURL = getBaseURL();
let tokenvalue = getToken();

$(window).on('load', function () {
    DepartmentList();
});

function DepartmentList() {
    BindSkeleton('line', $("#DepartmentDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PageNum: 1,
        PageSize: 10
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Department/GetDepartmentList`,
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
                RemoveSkeleton($("#DepartmentDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].departmentID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="Deletedepartment( event  ,\'' + data.data[key].departmentID + '\',\'' + data.data[key].departmentName + '\',\'' + data.data[key].updatelog + '\',\'' + key + '\')"></a> ';
                        dataArray.push({ "departmentCode": data.data[key].departmentCode, "departmentName": data.data[key].departmentName, "Action": ActionToAppend });

                    }

                    $('#DepartmentDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "departmentCode" },
                            { "data": "departmentName" },
                            {
                                "data": "Action",
                                className: "text-align-right",
                                ////className: "dt-center editor-edit",
                                //defaultContent: '<a class="btn btn-primary pull-right" onclick = openModal("' + data.companyID + '","' + data.eMailTemplateID +'")>Update</a> <a class="btn btn-danger pull-right">Delete</a> ',
                                orderable: false
                            }
                        ],
                    });
                }
                else {
                    $('#DepartmentDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'Department',
                    OperationType_Term: 'SELECT',
                    EntityName: 'mst_Department',
                    APIName: `${baseURL}/Department/GetDepartmentList`,
                    MethodName: 'mst_Department_GetList',
                    Narration: 'Get List of Department'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#DepartmentDatatable").parent());
        }
    });
}

function Deletedepartment(e, DepartmentID, departmentName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + departmentName + "</b> ?",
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
            if (DepartmentID != null && DepartmentID != undefined && DepartmentID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Department/DeleteDepartment?${$.param({ "departmentId": DepartmentID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#DepartmentDatatable").parent());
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
                                    AssociationID: DepartmentID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'Department',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'mst_department',
                                    APIName: `${baseURL}/Department/DeleteDepartment`,
                                    MethodName: 'mst_department_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'departmentName ' + departmentName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#DepartmentDatatable").parent());
                                $('#DepartmentDatatable').DataTable().clear().destroy();
                                DepartmentList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#DepartmentDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#DepartmentDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function openModal(departmentID, isNew) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'departmentID': departmentID,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#DepartmentDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/Department/CreateDepartment',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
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
            RemoveSkeleton($("#DepartmentDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            RemoveSkeleton($("#DepartmentDatatable").parent());
            // hideLoader();
        }
    });
}
function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');

}

function submitDepartment() {
    let data = $("#frmEmail").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmEmail'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let departmentID = $("#DepartmentID").val();
    // CompanyID: getEncryptedCompanyID();
    if ($("#frmEmail").valid()) {
        if (departmentID == null || departmentID == '') {
            BindSkeleton('line', $("#DepartmentDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Department/InsertDepartment`,
                //url: `${baseURL}/Department/InsertDepartment`,
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                //contentType: "application/json;charset=utf-8",
                dataType: 'json',
                //contentType: 'application/json',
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
                            AssociationType_Term: 'Department',
                            OperationType_Term: 'INSERT',
                            EntityName: 'mst_Department',
                            APIName: `${baseURL}/Department/InsertDepartment`,
                            MethodName: 'mst_Department_Insert',
                            NewJSON: json,
                            Narration: 'Department ' + $("#DepartmentID").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");
                        closeModal();

                        notify("success", "Success", res.message);
                        //window.location.reload();
                        RemoveSkeleton($("#DepartmentDatatable").parent());
                        $('#DepartmentDatatable').DataTable().clear().destroy();
                        DepartmentList();

                    }
                    else {
                        notify("error", "Error", res.message);
                        RemoveSkeleton($("#DepartmentDatatable").parent());
                        hideSpinner("#btn_save");
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#DepartmentDatatable").parent());
                    hideSpinner("#btn_save");
                }
            });

        }
        else {
            BindSkeleton('line', $("#DepartmentDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Department/UpdateDepartment`,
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
                            AssociationID: $("#DepartmentID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Department',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'mst_Department',
                            APIName: `${baseURL}/Department/UpdateDepartment`,
                            MethodName: 'mst_Department_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Department ' + $("#DepartmentID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");
                        closeModal();
                        notify("success", "Success", res.message);
                        //window.location.reload();
                        RemoveSkeleton($("#DepartmentDatatable").parent());
                        $('#DepartmentDatatable').DataTable().clear().destroy();
                        DepartmentList();
                    }
                    else {
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(departmentID, res.message);
                        }
                        else {
                            notify("error", "Error", res.message);
                            RemoveSkeleton($("#DepartmentDatatable").parent());
                            hideSpinner("#btn_save");
                        }
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#DepartmentDatatable").parent());
                    hideSpinner("#btn_save");
                }
            });

        }
    }

}


function errorMeassgaeAlert(departmentID, message) {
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
            openModal(departmentID, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#DepartmentDatatable").parent());
            $('#DepartmentDatatable').DataTable().clear().destroy();
            DepartmentList();
        }
    });
}