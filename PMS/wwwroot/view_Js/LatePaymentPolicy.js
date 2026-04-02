let baseURL = getBaseURL();
let tokenvalue = getToken();
$(window).on('load', function () {
    LatePaymentPolicyList();
});

function LatePaymentPolicyList() {
    BindSkeleton('line', $("#LatePaymentPolicyDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 10
    }
    $.ajax({
        type: "POST",

        data: JSON.stringify(data),
        url: `${baseURL}/LatePaymentPolicy/GetLatePaymentPolicyList`,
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
                RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].latePaymentID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + '  onclick="DeletelatePayment( event  ,\'' + data.data[key].latePaymentID + '\',\'' + data.data[key].minDays + '\',\'' + data.data[key].updatelog + '\')"></a >';

                        dataArray.push({ "minDays": data.data[key].minDays, "maxDays": data.data[key].maxDays, "chargePerDay": data.data[key].chargePerDay, "Action": ActionToAppend });

                    }

                    $('#LatePaymentPolicyDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "minDays" },
                            { "data": "maxDays" },
                            { "data": "chargePerDay" },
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
                    $('#LatePaymentPolicyDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'LatePaymentPolicy',
                    OperationType_Term: 'SELECT',
                    EntityName: 'res_latepaymentpolicy',
                    APIName: `${baseURL}/LatePaymentPolicy/GetLatePaymentPolicyList`,
                    MethodName: 'res_latepaymentpolicy_GetList',
                    Narration: 'Get List of Floor'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
        }
    });
}

function openModal(latePaymentID, isNew) {
    if (isNew) {
        $("#Add").addClass("display");
        $("#Edit").removeClass("display");
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyId': gePropertyID(),
        'latePaymentID': latePaymentID,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#LatePaymentPolicyDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/LatePaymentPolicy/AddLatePaymentPolicy',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {

            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmLpp").removeData('validator');
            $("#frmLpp").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmLpp");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Contain Load Fail");
            //hideLoader();
            RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
        }
    });
}

function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitLatePaymentPolicy(isSaveNew) {

    let data = $("#frmLpp").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmLpp'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let latePaymentID = $("#LatePaymentID").val();

    if ($("#frmLpp").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewLatePayment");
            $('#saveLatePayment').prop('disabled', true);
        }
        else {
            showSpinner("#saveLatePayment");
            $('#saveNewLatePayment').prop('disabled', true);
        }
        if (latePaymentID == null || latePaymentID == '') {
            //showLoader();
            BindSkeleton('line', $("#LatePaymentPolicyDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/LatePaymentPolicy/InsertLatePaymentPolicy`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                success: function (data) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: data.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'LatePaymentPolicy',
                            OperationType_Term: 'INSERT',
                            EntityName: 'res_latepaymentpolicy',
                            APIName: `${baseURL}/LatePaymentPolicy/InsertLatePaymentPolicy`,
                            MethodName: 'res_latepaymentpolicy_Insert',
                            NewJSON: json,
                            Narration: 'LatePayment ' + $("#MinDays").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $("#MinDays").val("");
                            $("#MaxDays").val("");
                            $("#ChargePerDay").val("");
                            hideSpinner("#saveNewLatePayment");
                            $('#saveLatePayment').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        // hideLoader();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
                        $('#LatePaymentPolicyDatatable').DataTable().clear().destroy();
                        LatePaymentPolicyList();
                    }
                    //closeModal();
                    //window.location.reload();
                },
                error: function (response) {
                    if (isSaveNew) {
                        hideSpinner("#saveNewLatePayment");
                        $('#saveLatePayment').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveLatePayment");
                        $('#saveNewLatePayment').prop('disabled', false);
                    }
                    notify("error", "Error", response.message);
                    //hideLoader();
                    RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
                }
            });
        }
        else {
            //showLoader();
            BindSkeleton('line', $("#LatePaymentPolicyDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/LatePaymentPolicy/UpdateLatePaymentPolicy`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#LatePaymentID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'LatePaymentPolicy',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'res_latepaymentpolicy',
                            APIName: `${baseURL}/LatePaymentPolicy/UpdateLatePaymentPolicy`,
                            MethodName: 'res_latepaymentpolicy_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'LatePayment ' + $("#MinDays").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            //$('#myModal form')[0].reset();
                            $("#MinDays").val("");
                            $("#MaxDays").val("");
                            $("#ChargePerDay").val("");
                            hideSpinner("#saveNewLatePayment");
                            $('#saveLatePayment').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
                        $('#LatePaymentPolicyDatatable').DataTable().clear().destroy();
                        LatePaymentPolicyList();
                    }
                    else {
                        if (isSaveNew) {
                            hideSpinner("#saveNewLatePayment");
                            $('#saveLatePayment').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveLatePayment");
                            $('#saveNewLatePayment').prop('disabled', false);
                        }
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(latePaymentID, res.message);
                        }
                        else {
                            RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
                            notify("error", "Error", res.message);
                        }
                    }

                    //closeModal();
                    //window.location.reload();
                },
                error: function (response) {
                    if (isSaveNew) {
                        hideSpinner("#saveNewLatePayment");
                        $('#saveLatePayment').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveLatePayment");
                        $('#saveNewLatePayment').prop('disabled', false);
                    }
                    notify("error", "Error", response.message);
                    //hideLoader();
                    RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
                }
            });
        }
    }

}

function errorMeassgaeAlert(latePaymentID, message) {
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
            openModal(latePaymentID, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
            $('#LatePaymentPolicyDatatable').DataTable().clear().destroy();
            LatePaymentPolicyList();
        }
    });
}

function DeletelatePayment(e, latePaymentID, minDays, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete min <b>" + minDays + "</b> days policy?",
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
            if (latePaymentID != null && latePaymentID != undefined && latePaymentID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/LatePaymentPolicy/DeleteLatePaymentPolicy?${$.param({ "LatePaymentID": latePaymentID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#LatePaymentPolicyDatatable").parent());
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
                                    AssociationID: latePaymentID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'LatePaymentPolicy',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'res_latepaymentpolicy',
                                    APIName: `${baseURL}/LatePaymentPolicy/DeleteLatePaymentPolicy`,
                                    MethodName: 'res_latepaymentpolicy_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'latePayment ' + latePaymentID + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
                                $('#LatePaymentPolicyDatatable').DataTable().clear().destroy();
                                LatePaymentPolicyList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#LatePaymentPolicyDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}