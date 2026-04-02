

const baseURL = getBaseURL();
const tokenValue = getToken();

function redirectToUserList() {
    window.location.href = "../User/Index";
}

function getUserList(isSuccess, message) {
    let input = new Object();
    input.companyID = getCompanyID();
    input.token = getToken();
    let url = `../User/UserList`;
    addSkeltonGrid();
    $.post(url, input, function (res) {
        if (res.statusCode == 401) {
            UnAuthorized();
        }
        else {
            removeSkeltonGrid();
            $("#userListMain").html(res);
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
                CompanyID: getEncryptedCompanyID(),
                PropertyID: gePropertyID(),
                UserID: getUserID(),
                PageURL: window.location.href,
                AssociationType_Term: 'User',
                OperationType_Term: 'SELECT',
                EntityName: 'usr_User',
                APIName: `${baseURL}/User/UserList`,
                MethodName: 'usr_User_GetList',
                Narration: 'Get List of User'
            }
            actionLog(actionLogData);
        }

    });
}


function swtAlertDeleteUser(e, userID, displayName, updateLog, rowID) {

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
            let url = `${baseURL}/user/DeleteUser?${$.param({ "UserId": userID, "updateLog": updateLog })}`;
            $.ajax({
                url: url,
                type: "GET",
                dataType: 'json',
                cache: false,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    //showLoader();
                    addSkeltonGrid();
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else {
                        if (res.success) {
                            let actionLogData = {
                                CompanyID: getEncryptedCompanyID(),
                                PropertyID: gePropertyID(),
                                AssociationID: userID,
                                UserID: getUserID(),
                                PageURL: window.location.href,
                                AssociationType_Term: 'User',
                                OperationType_Term: 'DELETE',
                                EntityName: 'usr_User',
                                APIName: `${baseURL}/user/DeleteUser`,
                                MethodName: 'usr_user_Delete',
                                OldJSON: JSON.stringify(item),
                                Narration: 'User ' + displayName + ' is Deleted'
                            }
                            actionLog(actionLogData);

                            //hideLoader();
                            removeSkeltonGrid();
                            $('#skelton_table').DataTable().clear().destroy();
                            getUserList(res.success, res.message);
                        }
                        else {
                            //hideLoader();
                            removeSkeltonGrid();
                        }
                    }

                },
                error: function (err) {
                    //hideLoader();
                    removeSkeltonGrid();
                    notify("error", "Error", err.responseText);
                }
            });

        }
    });

}

function editUserByID(input) {
    $.ajax({
        url: "../User/GetUserByID",
        type: "POST",
        dataType: 'html',
        data: input,
        cache: false,
        beforeSend: function () {
            showLoader();
        },
        complete: function () {
            hideLoader();
        },
        success: function (result) {
            if (result) {

                $("#userEditMain").html(result);
                $("#usrForm").removeData('validator');
                $("#usrForm").removeData('unobtrusiveValidation');
                $.validator.unobtrusive.parse("#usrForm");

                $('.selectpicker').selectpicker();
            }
        },
        error: function (err) {
            hideLoader();
            notify("error", "Error", err.responseText);
        }
    });
}

function addRoleWithProperty(model) {
    showLoader();
    $.post(`/User/RolWithPropertySetup`, model, function (res) {
        $("#roleWithProperty").html(res);
        hideLoader();
        //  let selectedProperty = $('#propertyIDs').val();
        $('#propertyIDs').val('');
        $('#roleID').val('');
        $('#propertyIDs').selectpicker('refresh');
        let totalRoleAssignWithPropertyCount = $('#usertable tbody tr').length;
        if (totalRoleAssignWithPropertyCount != undefined && totalRoleAssignWithPropertyCount > 0) {

            $("#btn_save").removeClass("hide");
            if ($("#btn_save").hasClass("show")) {
                $("#btn_save").addClass("show");
            };
        }
        else {
            $("#roleWithProperty").html("");
            if (!$("#btn_save").hasClass("hide")) {
                $("#btn_save").addClass("hide");
            }
            $("#btn_save").removeClass("show");
        };
    });
}

function updateUser() {
    if ($("#usrForm").valid()) {
        if (deletededProperty.length > 0) {
            $("#DeletededProperty").val(deletededProperty);
        }
        var newjsonobj = [].reduce.call(document.forms['usrForm'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        var form = $("#usrForm")[0];
        var input = new FormData(form);
        updateUserWithRolePropertyDetail(input, json);
    }
}

function updateUserWithRolePropertyDetail(input, json) {
    $.ajax({
        url: `${baseURL}/User/UpdateUserWithRolePropertyDetail`,
        type: "POST",
        data: input,
        enctype: 'multipart/form-data',
        processData: false,
        contentType: false,
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + tokenValue
        },
        beforeSend: function () {
            showLoader();
            showSpinner("#btn_save");
        },
        complete: function () {
            hideLoader();
        },
        success: function (res) {
            if (res.statusCode == 401) {
                UnAuthorized();
            }
            else
                if (res.success) {
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: $("#userID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'User',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'usr_User',
                        APIName: `${baseURL}/User/UpdateUserWithRolePropertyDetail`,
                        MethodName: 'usr_User_Update',
                        NewJSON: json,
                        OldJSON: $("#UserModel_jsonOldData").val(),
                        Narration: 'user ' + $("#displayUserName").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    notify("success", "Success", res.message);
                    hideSpinner("#btn_save");
                    redirectToUserList();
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

                    //notify("error", "Error", res.message);
                }


        },
        error: function (err) {
            hideLoader();
            notify("error", "Error", err.responseText);
            hideSpinner("#btn_save");
        }
    });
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
            redirectToUserList();
        }
    });
}

function changeUserTypeTerm(selectedUserTypeTerm) {
    if (selectedUserTypeTerm.value != "") {

        let companyID = $("#companyID").val();
        let userTypeTerm = selectedUserTypeTerm.value;

        $.ajax({
            url: `/Role/GetRoleListData?${$.param({
                "companyID": companyID, "roleID": null, "userTypeTerm": userTypeTerm, roleTypeTerm: null
            })}`,
            type: "GET",
            beforeSend: function () {
                showLoader();
            },
            complete: function () {
                hideLoader();
            },
            success: function (res) {
                if (res.success) {
                    let defaultOption = "<option value=''>Select Role</option>";
                    let roleDDL = $('#roleID');
                    roleDDL.empty();
                    if (res.data != null && res.data.length > 0) {
                        res.data.forEach(function (ele, ind) {
                            defaultOption = defaultOption + "<option value=" + ele.roleID + ">" + ele.roleName + "</option>"
                        });
                    }
                    roleDDL.append(defaultOption);

                    let propertyIDs = $("#propertyIDs").val();
                    if (propertyIDs != null && propertyIDs != undefined && propertyIDs.length > 0) {
                        addRoleWithPropertyItem();
                    }
                }
                else {
                    notify("error", "Error", res.message);
                }

            },
            error: function (err) {
                notify("error", "Error", err.responseText);

            }
        })
    }
}



function addSkeltonGrid() {
    $("#skelton_table").removeClass('hide');
    BindSkeleton('line', $("#skelton_table").parent());
    $("#userListMain").empty();
}

function removeSkeltonGrid() {
    $("#skelton_table").addClass('hide');
    $('.skeleton-post').remove();
}

function bindDataTable() {
    $("#usertable").DataTable({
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

function updateUserStatus(item) {
    let userObject = JSON.parse(item.getAttribute("data-userObject"))
    let activecheck = $('#' + userObject.userID).is(':checked');

    let data = {
        'TableName': 'usr_User',
        'UpdateColumnName': 'Status_Term',
        'UpdateColumnValue': (activecheck == true ? 'Active' : 'Block'),
        'Primarykey': 'UserID',
        'PrimarykeyValue': userObject.userID
    };
    $.ajax({
        type: "POST",
        url: `${baseURL}/Common/UpdateStatusTerm`,
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenValue
        },
        success: function (res) {
            if (res.success) {
                notify("success", "Success", res.message);
            }
            else {
                $('#' + userObject.userID).prop('checked', activecheck);
                notify("error", "Error", res.message);
            }
        },
        error: function (response) {
            $('#' + userObject.userID).prop('checked', activecheck);
            notify("error", "Error", response.responseText);
        }
    });
}

function openAccessRightModel() {
    //var userId = $('#userID').val();
    $.ajax({
        type: "POST",
        url: '/User/AccessRight',
        //contentType: "application/json;charset=utf-8",
        //datatype: "json",
        success: function (data) {

            $('#AccessRightModel').html(data);
            $('#AccessRightModel').modal({ backdrop: 'static', keyboard: true, show: true });
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}
function closeAccessRightModel() {
    $('#AccessRightModel').html('');
    $('#AccessRightModel').modal('hide');

}
function selectAllRight() {
    let dataArray = $("#userAccessRightTable").find('tr');
    let lenth = parseInt(dataArray.length);
    if ($('#selectAll').is(":checked")) {
        for (var i = 0; i <= lenth; i++) {
            $('#selectRight_' + i).prop('checked', true);
        }
    }
    else {
        for (var i = 0; i <= lenth; i++) {
            $('#selectRight_' + i).prop('checked', false);
        }
    }
}
function insertUserAccessRight(type) {

    let dataArray = $("#userAccessRightTable").find('tr');
    let lenth = parseInt(dataArray.length);
    let itemList = [];
    for (var i = 0; i <= lenth; i++) {
        if ($('#selectRight_' + i).is(":checked")) {
            let UserID = $('#userID').val();
            let AccessRightID = $("#rightId_" + i).val();
            let PropertyID = $("#PropertyId").val();
            let AssignOn = new Date().toISOString();
            let AssignBy = getUserID();
            let addWarehouse = { "UserID": UserID, "AccessRightID": AccessRightID, "PropertyID": PropertyID, "AssignOn": AssignOn, "AssignBy": AssignBy };
            itemList.push(addWarehouse);
        }
    }
    if ($("#PropertyId").val() != '' && itemList.length != 0) {
        $.ajax({
            type: "POST",
            data: JSON.stringify(itemList),
            url: `${getBaseURL()}/User/GetUserAccessRightInsert`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            beforeSend: function () {
                if (type == true) {
                    showSpinner("#btnuser_new_save");
                    $('#btnuser_save').prop('disabled', true);
                }
                else {
                    showSpinner("#btnuser_save");
                    $('#btnuser_new_save').prop('disabled', true);
                }
            },
            success: function (data) {
                if (data.success) {

                    notify("success", "Success", data.message);
                    if (type) {
                        hideSpinner("#btnuser_new_save");
                        $('#btnuser_save').prop('disabled', false);
                        $('#PropertyId').val('');
                        $("selectAll").prop('checked', false);
                        selectAllRight();
                    }
                    else {
                        closeAccessRightModel();
                    }

                    actionLogData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: $('#userID').val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'USER ACCESS RIGHT',
                        OperationType_Term: 'BULK INSERT',
                        EntityName: 'usr_UserAccessRights',
                        APIName: `${getBaseURL()}/User/GetUserAccessRightInsert`,
                        MethodName: 'usr_UserAccessRights_Insert',
                        NewJSON: JSON.stringify(itemList),
                        Narration: 'Insert Access Right for  ' + $('#employeeUserName').val() + ''
                    }
                    actionLog(actionLogData);
                }
                else {
                    notify("error", "Error", data.message);
                    if (type == false) {
                        hideSpinner("#btnuser_save");
                        $('#btnuser_new_save').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#btnuser_new_save");
                        $('#btnuser_save').prop('disabled', false);
                    }
                }
            },
            error: function (response) {
                notify("error", "Error", response.message);
                if (type == false) {
                    hideSpinner("#btnuser_save");
                    $('#btnuser_new_save').prop('disabled', false);
                }
                else {
                    hideSpinner("#btnuser_new_save");
                    $('#btnuser_save').prop('disabled', false);
                }
            }
        });
    }
    else if (itemList.length == 0 && $("#PropertyId").val() != '') {
        $.ajax({
            type: "GET",
            url: `${getBaseURL()}/User/DeleteUserAccessRight?${$.param({ "UserId": $('#userID').val(), "propertyId": $("#PropertyId").val() })}`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            beforeSend: function () {
                if (type == true) {
                    showSpinner("#btnuser_new_save");
                    $('#btnuser_save').prop('disabled', true);
                }
                else {
                    showSpinner("#btnuser_save");
                    $('#btnuser_new_save').prop('disabled', true);
                }
            },
            success: function (data) {
                if (data.success) {

                    notify("success", "Success", data.message);
                    if (type) {
                        hideSpinner("#btnuser_new_save");
                        $('#btnuser_save').prop('disabled', false);

                        $('#PropertyId').val('');
                        $("selectAll").prop('checked', false);
                        selectAllRight();
                    }
                    else {
                        closeAccessRightModel();
                    }

                    actionLogData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: $('#userID').val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'USER ACCESS RIGHT',
                        OperationType_Term: 'BULK INSERT',
                        EntityName: 'usr_UserAccessRights',
                        APIName: `${getBaseURL()}/User/GetUserAccessRightInsert`,
                        MethodName: 'usr_UserAccessRights_Insert',
                        NewJSON: JSON.stringify(itemList),
                        Narration: 'Insert Access Right for  ' + $('#employeeUserName').val() + ''
                    }
                    actionLog(actionLogData);
                }
                else {
                    notify("error", "Error", data.message);
                    if (type == false) {
                        hideSpinner("#btnuser_save");
                        $('#btnuser_new_save').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#btnuser_new_save");
                        $('#btnuser_save').prop('disabled', false);
                    }
                }
            },
            error: function (response) {
                notify("error", "Error", response.message);
                if (type == false) {
                    hideSpinner("#btnuser_save");
                    $('#btnuser_new_save').prop('disabled', false);
                }
                else {
                    hideSpinner("#btnuser_new_save");
                    $('#btnuser_save').prop('disabled', false);
                }
            }
        });
    }
    else {
        notify("error", "Error", "Please Select Property");
    }

}
function propertySelect() {
    if ($("#PropertyId").val() != '') {
        $.ajax({
            type: "GET",
            url: `${getBaseURL()}/User/selectedUserAccessRightList?${$.param({ "accessRightId": '', "propertyId": $("#PropertyId").val(), "userId": $('#userID').val() })}`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            success: function (data) {
                if (data.success) {
                    if (data != null && data.data != null) {
                        let dataArray = $("#userAccessRightTable").find('tr');
                        let lenth = parseInt(dataArray.length);

                        selectAllRight();
                        for (var i = 0; i < data.data.length; i++) {
                            for (var j = 0; j <= lenth; j++) {
                                let itemId = $("#selectRight_" + j).data("rightid");
                                if (itemId == data.data[i].AccessRightID) {
                                    $("#selectRight_" + j).prop('checked', true);
                                }
                            }
                        }
                    }
                    else {
                        notify("error", "Error", data.message);
                    }
                }
                else {
                    notify("error", "Error", data.message);
                }
            },
            error: function (response) {
                notify("error", "Error", response.message);
            }
        });
    }
    else {
        selectAllRight();
    }
}