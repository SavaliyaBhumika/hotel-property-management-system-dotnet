const baseURL = getBaseURL();
const tokenvalue = getToken();


function openModal() {
    $("#myModal").modal('show');
    $("#frmPassword").removeData('validator');
    $("#frmPassword").removeData('unobtrusiveValidation');
    $.validator.unobtrusive.parse("#frmPassword");
}
function closeModal() {
    $("#myModal").modal('hide');
}

function getDisplayName() {
    let fname = $("#firstName").val();
    let lname = $("#lastName").val();
    let displayName = "";
    if (fname != null && fname != undefined && fname.trim() != "") {
        displayName = fname;
    }

    if (lname != null && lname != undefined && lname.trim() != "") {
        displayName = `${displayName}  ${lname}`;
    }
    $("#DisplayUserName").val(displayName);
}

function submitProfile() {
    let input = $("#frmProfile").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmProfile'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);

    if ($("#frmPassword").valid()) {
        showLoader();
        $.ajax({
            type: "POST",
            url: `${baseURL}/User/UpdateUser`,
            dataType: 'json',
            contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
            data: input,
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            beforeSend: function () {
                showSpinner("#btn_save");
            },
            success: function (data) {
                if (data.statusCode == 401) {
                    UnAuthorized();
                }
                else if (data.success) {
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: $("#UserID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'USER',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'usr_User',
                        APIName: `${baseURL}/User/UpdateUser`,
                        MethodName: 'usr_User_Update',
                        NewJSON: json,
                        OldJSON: $("#jsonOldData").val(),
                        Narration: 'User ' + $("#UserName").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    hideSpinner("#btn_save");
                    closeModal();
                    hideLoader();
                    notify("success", "Success", data.message);
                }
                else {
                    hideLoader();
                    notify("error", "Error", data.message);
                    hideSpinner("#btn_save");
                }
            },
            error: function (err) {
                hideLoader();
                notify("error", "Error", err.message);
                hideSpinner("#btn_save");

            }
        });


    }

}


function UpdatePassword() {
    let password = $("#newPassword").val();
    let currentPassword = $("#currentPassword").val();
    let userid = $("#UserID").val();
    if ($("#frmPassword").valid()) {
        showLoader();
        $.ajax({
            type: "POST",
            url: `/User/UpdatePassword?${$.param({ "Password": password, "currentPassword": currentPassword, "userId": userid})}`,
            dataType: 'json',
            contentType: 'application/json;charset=utf-8',
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            beforeSend: function () {
                showSpinner("#btn_save");
            },
            success: function (data) {
                if (data.statusCode == 401) {
                    UnAuthorized();
                }
                else if (data.success) {
                    hideSpinner("#btn_save");
                    closeModal();
                    hideLoader();
                    $("#Password").val(data.data);
                    $("#ConfirmPassword").val(data.data);
                    notify("success", "Success", data.message);
                }
                else {
                    hideLoader();
                    notify("error", "Error", data.message);
                    hideSpinner("#btn_save");
                }
            },
            error: function (err) {
                hideLoader();
                notify("error", "Error", err.message);
                hideSpinner("#btn_save");
            }
        });


    }

}