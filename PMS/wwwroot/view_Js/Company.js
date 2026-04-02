$(document).ready(function () {

    $("#addressCopy").change(function (event) {
        if (event.target.checked) {
            $("#Country_1").val($("#Country_0").val());
            $("#State_1").val($("#State_0").val());
            $("#City_1").val($("#City_0").val());
            $("#Add1_1").val($("#Add1_0").val());
            $("#ZipCode_1").val($("#ZipCode_0").val());
        }
        else {
            $("#Country_1").val("");
            $("#State_1").val("");;
            $("#City_1").val("");
            $("#Add1_1").val("");
            $("#ZipCode_1").val("");
        }
    });
});

function changeAddressCopy(event) { 
    if (event.checked) {
        $("#Country_1").val($("#Country_0").val());
        $("#State_1").val($("#State_0").val());
        $("#City_1").val($("#City_0").val());
        $("#Add1_1").val($("#Add1_0").val());
        $("#ZipCode_1").val($("#ZipCode_0").val());
    }
    else {
        $("#Country_1").val("");
        $("#State_1").val("");;
        $("#City_1").val("");
        $("#Add1_1").val("");
        $("#ZipCode_1").val("");
    } 
}

function updateCompany() {
            if ($("#companyForm").valid()) {
                var form = $("#companyForm")[0];
                var newjsonobj = [].reduce.call(document.forms['companyForm'].elements, (a, b) => (a[b.name] = b.value, a), {});
                delete newjsonobj.jsonOldData;
                var json = JSON.stringify(newjsonobj, 0, 4);
                var input = new FormData(form);
                let tokenvalue = getToken();
                let baseURL = getBaseURL();


                $.ajax({
                    url: `${baseURL}/Company/UpdateCompany`,
                    type: "POST",
                    data: input,
                    enctype: 'multipart/form-data',
                    processData: false,
                    contentType: false,
                    cache: false,
                    headers: {
                        'Authorization': 'Bearer ' + tokenvalue
                    },
                    beforeSend: function(){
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
                                AssociationID: $("#company_CompanyID").val(),
                                UserID: getUserID(),
                                PageURL: window.location.href,
                                AssociationType_Term: 'Company',
                                OperationType_Term: 'UPDATE',
                                EntityName: 'mst_company',
                                APIName: `${baseURL}/Company/UpdateCompany`,
                                MethodName: 'mst_Company_Update',
                                NewJSON: json,//JSON.stringify(input),
                                OldJSON: $("#company_jsonOldData").val(),
                                Narration: 'CompanyName ' + $("#company_CompanyName").val() + ' is Updated'
                            }
                            actionLog(actionData);
                            if (res.success) {
                                hideSpinner("#btn_save");
                                notify("success", "Success", res.message);
                                redirectToPropertyList();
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
                    },
                    complete: function () {
                        hideLoader();
                    },
                    error: function (err) {
                        notify("error", "Error", err.responseText);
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
            showLoader();            window.location.reload();            hideLoader();
        }
        else {
            redirectToPropertyList();
        }
    });
}

function redirectToPropertyList() {
    window.location.href = "../Property/Index";
}


function changeCompanyLogoFile(event) { 
    var reader = new FileReader(); 
    if (event.target.files.length > 0) {
        reader.onload = function () {
            $("#companyLogoImage").attr("src", reader.result);
        };
        reader.readAsDataURL(event.target.files[0]);
    }
    else {
        $("#companyLogoImage").attr("src", defaultCompanyImageURL); 
    }
}