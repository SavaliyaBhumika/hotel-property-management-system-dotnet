const baseURL = getBaseURL();
const tokenvalue = getToken();

function addSkeltonGrid() {
    $("#skelton_table").removeClass('hide');
    BindSkeleton('line', $("#skelton_table").parent());
    $("#userListMain").empty();
}

function removeSkeltonGrid() {
    $("#skelton_table").addClass('hide');
    $('.skeleton-post').remove();
}

function getRoleList(isSuccess, message) {

    let input = new Object();
    input.companyID = getCompanyID();
    input.token = getToken();
    let url = `../Role/GetRoleList`;
    addSkeltonGrid();
    $.post(url, input, function (res) {
        if (res.statusCode == 401) {
            UnAuthorized();
        }
        else {
            removeSkeltonGrid();
            $("#roleListMain").html(res);
            bindDataTable();
            if (isSuccess != undefined) {
                if (isSuccess) {
                    notify("success", "Success", message);
                }
                else if (isSuccess == false) {
                    notify("error", "Error", message);
                }
            }
            let actionLogData = {
                CompanyID: getCompanyID(),
                PropertyID: gePropertyID(),
                UserID: getUserID(),
                PageURL: window.location.href,
                AssociationType_Term: 'Role',
                OperationType_Term: 'SELECT',
                EntityName: 'usr_Role',
                APIName: `${baseURL}/Role/RoleList`,
                MethodName: 'usr_role_GetList',
                Narration: 'Get List of Role'
            }
            actionLog(actionLogData);
        }

    });
}


function changeRights(eventType, eventValue, totalSubItem, mainItemNo) {
    switch (eventType) {
        case "export":
            setAllSubExport(totalSubItem, mainItemNo, eventValue.checked);
            break;
        case "create":
            setAllSubCreate(totalSubItem, mainItemNo, eventValue.checked);

            break;
        case "update":
            setAllSubUpdate(totalSubItem, mainItemNo, eventValue.checked);

            break;
        case "delete":
            setAllSubDelete(totalSubItem, mainItemNo, eventValue.checked);

            break;
        case "view":
            setAllSubView(totalSubItem, mainItemNo, eventValue.checked);

            break;
        default:
    }
}

function setAllSubExport(maxNumber, mainItemNo, isChecked) {
    for (let i = 0; i < maxNumber; i++) {
        $("#export__" + i + "_" + mainItemNo).prop("checked", isChecked);
    }
}

function setAllSubCreate(maxNumber, mainItemNo, isChecked) {
    for (let i = 0; i < maxNumber; i++) {
        $("#create__" + i + "_" + mainItemNo).prop("checked", isChecked);
    }
}

function setAllSubDelete(maxNumber, mainItemNo, isChecked) {
    for (let i = 0; i < maxNumber; i++) {
        $("#delete__" + i + "_" + mainItemNo).prop("checked", isChecked);
    }
}

function setAllSubUpdate(maxNumber, mainItemNo, isChecked) {
    for (let i = 0; i < maxNumber; i++) {
        $("#update__" + i + "_" + mainItemNo).prop("checked", isChecked);
    }
}

function setAllSubView(maxNumber, mainItemNo, isChecked) {
    for (let i = 0; i < maxNumber; i++) {
        $("#view__" + i + "_" + mainItemNo).prop("checked", isChecked);
    }
}

function changeSubRights(eventType, eventValue, totalSubItem, mainItemNo) {

    switch (eventType) {
        case "export":
            setExport(totalSubItem, mainItemNo, eventValue.checked);
            break;
        case "create":
            setCreate(totalSubItem, mainItemNo, eventValue.checked);

            break;
        case "update":
            setUpdate(totalSubItem, mainItemNo, eventValue.checked);

            break;
        case "delete":
            setDelete(totalSubItem, mainItemNo, eventValue.checked);

            break;
        case "view":
            setView(totalSubItem, mainItemNo, eventValue.checked);

            break;
        default:
    }
}

function setExport(maxNumber, mainItemNo, isChecked) {
    if (isChecked) {
        let isAllChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#export__" + i + "_" + mainItemNo).prop('checked') != isChecked) {
                isAllChecked = false;
            }
        }
        if (isAllChecked == true) {
            $("#export_" + mainItemNo).prop("checked", isChecked);
        }
    }
    else {
        let isAllUnChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#export__" + i + "_" + mainItemNo).prop('checked') == isChecked) {
                isAllUnChecked = false;
            }
        }
        if (isAllUnChecked == false) {
            $("#export_" + mainItemNo).prop("checked", isChecked);
        }
    }
}


function setCreate(maxNumber, mainItemNo, isChecked) {
    if (isChecked) {
        let isAllChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#create__" + i + "_" + mainItemNo).prop('checked') != isChecked) {
                isAllChecked = false;
            }
        }
        if (isAllChecked == true) {
            $("#create_" + mainItemNo).prop("checked", isChecked);
        }
    }
    else {
        let isAllUnChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#create__" + i + "_" + mainItemNo).prop('checked') == isChecked) {
                isAllUnChecked = false;
            }
        }
        if (isAllUnChecked == false) {
            $("#create_" + mainItemNo).prop("checked", isChecked);
        }
    }
}

function setDelete(maxNumber, mainItemNo, isChecked) {
    if (isChecked) {
        let isAllChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#delete__" + i + "_" + mainItemNo).prop('checked') != isChecked) {
                isAllChecked = false;
            }
        }
        if (isAllChecked == true) {
            $("#delete_" + mainItemNo).prop("checked", isChecked);
        }
    }
    else {
        let isAllUnChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#delete__" + i + "_" + mainItemNo).prop('checked') == isChecked) {
                isAllUnChecked = false;
            }
        }
        if (isAllUnChecked == false) {
            $("#delete_" + mainItemNo).prop("checked", isChecked);
        }
    }
}

function setUpdate(maxNumber, mainItemNo, isChecked) {
    if (isChecked) {
        let isAllChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#update__" + i + "_" + mainItemNo).prop('checked') != isChecked) {
                isAllChecked = false;
            }
        }
        if (isAllChecked == true) {
            $("#update_" + mainItemNo).prop("checked", isChecked);
        }
    }
    else {
        let isAllUnChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#update__" + i + "_" + mainItemNo).prop('checked') == isChecked) {
                isAllUnChecked = false;
            }
        }
        if (isAllUnChecked == false) {
            $("#update_" + mainItemNo).prop("checked", isChecked);
        }
    }
}

function setView(maxNumber, mainItemNo, isChecked) {

    if (isChecked) {
        let isAllChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#view__" + i + "_" + mainItemNo).prop('checked') != isChecked) {
                isAllChecked = false;
            }
        }
        if (isAllChecked == true) {
            $("#view_" + mainItemNo).prop("checked", isChecked);
        }
    }
    else {
        let isAllUnChecked = true;
        for (let i = 0; i < maxNumber; i++) {
            if ($("#view__" + i + "_" + mainItemNo).prop('checked') == isChecked) {
                isAllUnChecked = false;
            }
        }
        if (isAllUnChecked == false) {
            $("#view_" + mainItemNo).prop("checked", isChecked);
        }
    }
}




function SaveRole() {
    if ($("#frm_role").valid()) {

        var form = $("#frm_role")[0];
        var input = new FormData(form);
        var newjsonobj = [].reduce.call(document.forms['frm_role'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        $.ajax({
            url: `${baseURL}/Role/InsertRoleWithRights`,
            type: "POST",
            data: input,
            cache: false,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            beforeSend: function () {
                showLoader();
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
                        AssociationType_Term: 'Role',
                        OperationType_Term: 'INSERT',
                        EntityName: 'usr_Role',
                        APIName: `${baseURL}/Role/InsertRoleWithRights`,
                        MethodName: 'usr_Role_Insert',
                        NewJSON: json,//JSON.stringify(input),
                        Narration: 'Role ' + $("#roleName").val() + ' is Inserted'
                    }
                    actionLog(actionData);
                    notify("success", "Success", res.message);
                    redirectToRoleList();
                }
                else {
                    notify("error", "Error", res.message);
                }
            },
            complete: function () {
                hideLoader();
            },
            error: function (err) {
                hideLoader();
            }
        });
    }
}

function UpdateRole() {
    if ($("#frm_role").valid()) {
        var newjsonobj = [].reduce.call(document.forms['frm_role'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        var form = $("#frm_role")[0];
        var input = new FormData(form);

        $.ajax({
            url: `${baseURL}/Role/UpdateRoleWithRights`,
            type: "POST",
            data: input,
            cache: false,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            beforeSend: function () {
                showLoader();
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
                        AssociationID: $("#roleModel_RoleID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Role',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'usr_Role',
                        APIName: `${baseURL}/Role/UpdateRoleWithRights`,
                        MethodName: 'usr_Role_Update',
                        NewJSON: json,//JSON.stringify(input),
                        OldJSON: $("#roleModel_jsonOldData").val(),
                        Narration: 'Role ' + $("#roleName").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    notify("success", "Success", res.message);
                    hideSpinner("#btn_save");
                    redirectToRoleList();
                }
                else {
                    if (res.statusValueCode != 1) {
                        hideLoader();
                        errorMeassgaeAlert(res.message);
                    }
                    else {
                        hideLoader();
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }

                    // notify("error", "Error", res.message);
                }
            },
            complete: function () {
                hideLoader();
            },
            error: function (err) {
                hideLoader();
                hideSpinner("#btn_save");
            }
        });
    }

}

function errorMeassgaeAlert(message) {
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
            showLoader();
            window.location.reload();
            hideLoader();
        }
        else {
            redirectToRoleList();
        }
    });
}

function redirectToRoleList() {
    window.location.href = "../Role/Index";
}


function changeRoleTypeTerm(selectedRoleTypeTerm) {
    if (selectedRoleTypeTerm.value != "") {
        let roleTypeTerm = selectedRoleTypeTerm.value;
        getRoleRights(roleTypeTerm);
    }
    else {
        $("#roleWithRight").html("");
    }
}

function getRoleRights(roleTypeTerm) {
    let input = new Object();
    let roleRightJsonString = $("#RoleRightJsonString").val();
    input.moduleName_Term = roleTypeTerm;
    input.roleRightJsonString = roleRightJsonString;
    input.companyID = getEncryptedCompanyID();
    $.post(`/Role/RoleRightList`, input, function (res) {

        $("#roleWithRight").html(res);
    });
}

function swtAlertDeleteRole(e, roleId, displayName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + displayName + "</b> ?",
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
            if (roleId != null && roleId != undefined && roleId != "") {

                let url = `${baseURL}/role/DeleteRole?${$.param({ "roleId": roleId, "updateLog": updateLog })}`;
                $.ajax({
                    url: url,
                    type: "GET",
                    dataType: 'json',
                    cache: false,
                    headers: {
                        'Authorization': 'Bearer ' + tokenvalue
                    },
                    beforeSend: function () {
                        //showLoader();
                        addSkeltonGrid();
                    },
                    success: function (result) {
                        if (result.statusCode == 401) {
                            UnAuthorized();
                        }
                        else {
                            if (result.success) {
                                notify("success", "Success", result.message);
                                let actionLogData = {
                                    CompanyID: getEncryptedCompanyID(),
                                    PropertyID: gePropertyID(),
                                    AssociationID: roleId,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'Role',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'usr_Role',
                                    APIName: `${baseURL}/role/DeleteRole`,
                                    MethodName: 'usr_Role_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Role ' + displayName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                removeSkeltonGrid();
                                $('#skelton_table').DataTable().clear().destroy();
                                getRoleList();
                            }
                            else {
                                removeSkeltonGrid();
                                notify("error", "Error", result.message);
                            }
                        }

                    },
                    complete: function () {
                        //hideLoader();
                        removeSkeltonGrid();
                    },
                    error: function (error) {
                        //hideLoader();
                        removeSkeltonGrid();
                    }
                });
            }
        }
    });
}


function bindDataTable() {
    $("#roletable").DataTable({
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        //"dom": "Blfrtip",
        "lengthMenu": [[10, 25, 100, -1], [10, 25, 100, "All"]],
        "pageLength": 10,
        "filter": true,
        "orderMulti": false,
        "columnDefs": [
            { orderable: false, targets: -1 }
        ]
    });
}