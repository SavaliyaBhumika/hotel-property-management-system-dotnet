
let tokenvalue = getToken();
let baseURL = getBaseURL();

$(document).ready(function () {
    $("#propertyLogoFileBrowser").change(function (event) {

        var reader = new FileReader();
        reader.onload = function () {
            $("#propertyLogoImage").attr("src", reader.result);
        };
        reader.readAsDataURL(event.target.files[0]);
    });
});

function getPropertiesWithRefreshToken() {

    let selectedProperty = gePropertyID(); 
    if (selectedProperty != "" && selectedProperty != undefined && selectedProperty != null) {

        let input = getSession();
        input.defaultPropertyID = null;
        input.propertyName = '';
        $.ajax({
            url: `../LOGIN/GetRegenerateToken`,
            type: "POST",
            dataType: 'json',
            contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
            data: input,
            cache: false,
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            beforeSend: function () {
                showLoader();
            },
            success: function (res) {
                if (res.success) {
                    clearPropertyId();
                    setRefreshTokenWithData(res.data.response);
                    setReservationConfigData(res.data.configuration);
                    getPropertyList(undefined, undefined);
                }
                else {
                    notify("error", "Error", res.message);
                }
            },
            error: function (err) {
                notify("error", "Error", err.responseText);
            }
        }); 
    }
    else {
        getPropertyList(undefined, undefined);
    }
}

function getPropertyList(isSuccess, message) {
    let tokenValue = getToken(); 
    let url = `../Property/PropertyList?token=${tokenValue}`;
    showLoader();
    $.get(url, function (res) {
        if (res.statusCode == 401) {
            UnAuthorized();
        }
        else {
            $("#propertyListMain").html(res);
            hideLoader();
            if (isSuccess != undefined) {
                if (isSuccess) {
                    notify("success", "Success", message);
                }
                else if (isSucess == false) {
                    notify("error", "Error", message);
                }
            }
            let actionLogData = {
                CompanyID: getEncryptedCompanyID(),
                PropertyID: gePropertyID(),
                UserID: getUserID(),
                PageURL: window.location.href,
                AssociationType_Term: 'Property',
                OperationType_Term: 'SELECT',
                EntityName: 'pro_property',
                APIName: `${baseURL}/Property/PropertyList`,
                MethodName: 'pro_Property_GetList',
                Narration: 'Get List of Property'
            }
            actionLog(actionLogData);
        }

    });
}

function getUserRightWisePropertyList(isSuccess, message) {
    let tokenValue = getToken();
    let url = `../Property/SelectProperty?token=${tokenValue}`;
    showLoader();
    $.get(url, function (res) {
        if (res.statusCode == 401) {
            UnAuthorized();
        }
        else {
            $("#propertyListMain").html(res);
            hideLoader();
            if (isSuccess != undefined) {
                if (isSuccess) {
                    notify("success", "Success", message);
                }
                else if (isSucess == false) {
                    notify("error", "Error", message);
                }
            }
            let actionLogData = {
                CompanyID: getEncryptedCompanyID(),
                PropertyID: gePropertyID(),
                UserID: getUserID(),
                PageURL: window.location.href,
                AssociationType_Term: 'Property',
                OperationType_Term: 'SELECT',
                EntityName: 'pro_property',
                APIName: `${baseURL}/Property/PropertyList`,
                MethodName: 'pro_Property_GetList',
                Narration: 'Get List of Property'
            }
            actionLog(actionLogData);
        }

    });
}

function editProperty(companyID, propertyID) {
    let input = new Object();
    input.companyID = companyID;
    input.propertyID = propertyID;
    input.token = getToken();

    $.ajax({
        url: "../Property/GetPropertyByID",
        type: "POST",
        dataType: 'html',
        data: { input },
        cache: false,
        beforeSend: function () {
            showLoader();
        },
        success: function (result) {
            if (result) {
                $("#mainPropertyView").html(result);
                $("#propertyForm").removeData('validator');
                $("#propertyForm").removeData('unobtrusiveValidation');
                $.validator.unobtrusive.parse("#propertyForm");

            }
            hideLoader();
        },
        error: function (error) {
            hideLoader();
        }
    });
}


function updateProperty() {
    if ($("#propertyForm").valid()) {
        var form = $("#propertyForm")[0];
        let tokenvalue = getToken();
        let baseURL = getBaseURL(); //
        var input = new FormData(form);
        var newjsonobj = [].reduce.call(document.forms['propertyForm'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);

        $.ajax({
            url: `${baseURL}/Property/UpdateProperty`,
            type: "POST",
            data: input,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            cache: false,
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
                        AssociationID: $("#proprtyModel_PropertyID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Property',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'pro_property',
                        APIName: `${baseURL}/Property/UpdateProperty`,
                        MethodName: 'pro_Property_Update',
                        NewJSON: json, 
                        OldJSON: $("#proprtyModel_jsonOldData").val(),
                        Narration: 'Property ' + $("#proprtyModel_DisplayName").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    if (res.success) {
                        hideSpinner("#btn_save");
                        notify("success", "Success", res.message);
                        window.location.href = "/Property/Index";
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                }
                else {
                    if (res.statusValueCode != 1) {
                        errorMeassgaeAlert(res.message);
                    }
                    else {
                        hideLoader();
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }


                }
            }, complete: function () {
                hideLoader();
            },
            error: function (err) {
                hideLoader();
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
            window.location.href = "/Property/Index";
        }
    });
}

function loadFile(event) {
    if (event.target.files.length > 0) {
        var image = document.getElementById('propertyLogoImage');
        image.src = URL.createObjectURL(event.target.files[0]);
    }
    else {
        $("#propertyLogoImage").attr("src", defaultPropertyImageURL);
    }
};

function saveProperty() {
    if ($("#propertyForm").valid()) {
        var form = $("#propertyForm")[0];
        var input = new FormData(form);
        var newjsonobj = [].reduce.call(document.forms['propertyForm'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);

        $.ajax({
            url: `${baseURL}/Property/InsertProperty`,
            type: "POST",
            data: input,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            cache: false,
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
                        AssociationID: res.data,
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Property',
                        OperationType_Term: 'INSERT',
                        EntityName: 'pro_property',
                        APIName: `${baseURL}/Property/InsertProperty`,
                        MethodName: 'pro_Property_Insert',
                        NewJSON: json,//JSON.stringify(input),
                        Narration: 'Property ' + $("#proprtyModel_DisplayName").val() + ' is Inserted'
                    }
                    actionLog(actionData);
                    if (res.success) {
                        hideSpinner("#btn_save");
                        notify("success", "Success", res.message);
                        window.location.href = "/Property/Index";
                    }
                    else {
                        hideLoader();
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                }
                else {
                    hideLoader();
                    notify("error", "Error", res.message);
                    hideSpinner("#btn_save");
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


function swtAlertDeleteProperty(e, propertyID, displayName, updateLog, rowID) {
  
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
            if (propertyID != null && propertyID != undefined && propertyID != "") {
                $.ajax({
                    url: `${baseURL}/Property/DeleteProperty?${$.param({ "propertyID": propertyID, "updateLog": updateLog })}`,
                    type: 'GET',
                    dataType: 'json',
                    cache: false,
                    headers: {
                        'Authorization': 'Bearer ' + tokenvalue
                    },
                    beforeSend: function () {
                        showLoader();
                    },
                    success: function (res) {
                        let actionLogData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: propertyID,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Property',
                            OperationType_Term: 'DELETE',
                            EntityName: 'pro_property',
                            APIName: `${baseURL}/Property/DeleteProperty`,
                            MethodName: 'pro_Property_Delete',
                            OldJSON: JSON.stringify(item),
                            Narration: 'Property ' + displayName + ' is Deleted'
                        }
                        actionLog(actionLogData);
                        if (res.success) {
                            getPropertyList(true, res.message);
                        }
                        else {
                            hideLoader();
                            notify("error", "Error", res.message);
                        }
                    },
                    error: function (err) {
                        hideLoader();
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });


}


function setPropertyWithRegenerateToken(companyID, propertyID, propertyName) { 

    let input = getSession();
    input.defaultPropertyID = propertyID;
    input.propertyName = propertyName;

    $.ajax({
        url: `../LOGIN/GetRegenerateToken`,
        type: "POST",
        dataType: 'json',
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        data: input,
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        beforeSend: function () {
            showLoader();
        },
        success: function (res) {
            if (res.success) {
                setPropertyID(propertyID);
                setRefreshTokenWithData(res.data.response);
                setReservationConfigData(res.data.configuration);
                let tokenvalue = getToken(); 
                window.location.href = `../Home/SwitchboardLayout?companyID=${companyID}&propertyID=${propertyID}&data=${tokenvalue}`;
            }
            else {
                hideLoader();
                notify("error", "Error", res.message);
            }
        },
        error: function (err) {
            hideLoader();
            notify("error", "Error", err.responseText);
        }
    });


}



function setEmptyPropertyWithRegenerateToken() {
    let input = getSession();
    input.defaultPropertyID = null;
    $.ajax({
        url: `../Account/ReGenerateToken`,
        type: "POST",
        dataType: 'json',
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        data: input,
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (res) {
            if (res.success) {
                clearPropertyId();
                setRefreshTokenWithData(res.data);
            }
            else {
                notify("error", "Error", res.message);
            }
        },
        error: function (err) {
            notify("error", "Error", err.responseText);
        }
    });
}

