
let tokenvalue = getToken();
let baseURL = getBaseURL();



function loadDropdownList() {
    showLoader();
    let input = new Object();
    input.token = getToken();
    input.companyID = getCompanyID(); 
    let url = `../CompanyConfig/CompanyConfigList`;

    $.post(url, input, function (res) {
        $("#frmCompnayConfig").removeData('validator');
        $("#frmCompnayConfig").removeData('unobtrusiveValidation');
        $.validator.unobtrusive.parse("#frmCompnayConfig");
        $("#companyconfigList").html(res);
        hideLoader();
    });

}



function submitCompanyConfig() {
    let companyId = $("#CompanyID").val();
    if ($("#frmCompnayConfig").valid()) {
        let data = $("#frmCompnayConfig").serialize();
        var newjsonobj = [].reduce.call(document.forms['frmCompnayConfig'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        if (companyId == null || companyId == '') {

            $.ajax({
                type: "POST",
                url: `${baseURL}/Companyconfig/InsertCompanyconfig`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSpinner("#btn_save");
                },
                success: function (data) {
                    hideSpinner("#btn_save");
                    alert('Record Inserted Successfully');
                    window.location.reload();
                },
                error: function () {
                    alert("Reocrd Inserted failed.");
                }
            });
        }
        else {
            showLoader();

            $.ajax({
                type: "PUT",
                url: `${baseURL}/Companyconfig/UpdateCompanyconfig`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                cache: false,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue,
                    'Access-Control-Allow-Origin': '*'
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
                            AssociationID: $("#FloorID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Companyconfig',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'mst_Companyconfig',
                            APIName: `${baseURL}/Companyconfig/UpdateCompanyconfig`,
                            MethodName: 'mst_Companyconfig_Update',
                            NewJSON: json,//JSON.stringify(input),
                            OldJSON: $("#configModel_jsonOldData").val(),
                            Narration: 'Floor ' + $("#FloorNo").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (res.success) {
                            window.location.reload();
                            hideLoader();
                            notify("success", "Success", res.message);
                            hideSpinner("#btn_save");
                        }
                        else {
                            hideLoader();
                            notify("error", "Error", res.message);
                            hideSpinner("#btn_save");
                        }
                       
                    }
                    else {
                        if (res.statusValueCode != 1) {
                            hideLoader();
                            errorMeassgaeAlert(companyId, res.message);
                        }
                        else {
                            hideLoader();
                            notify("error", "Error", res.message);
                            hideSpinner("#btn_save");
                        }

                      
                    }
                },
                error: function (err) {
                    notify("error", "Error", err.message);
                    hideLoader();
                    hideSpinner("#btn_save");
                }
            });
        }
    }

}

function errorMeassgaeAlert(companyId, message) {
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
            showLoader();
            window.location.reload();
            hideLoader();
        }
    });
}