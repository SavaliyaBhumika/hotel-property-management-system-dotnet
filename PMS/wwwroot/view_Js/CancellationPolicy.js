const baseURL = getBaseURL();
const tokenvalue = getToken();

$(window).on('load', function () {
    getCancellationPolicy();
});

function getCancellationPolicy() {
    BindSkeleton('line', $("#CancellationPolicyDatatable").parent());

    let data = {
        CompanyID: getCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 10
    }
    $.ajax({
        type: "POST",
        url: `${baseURL}/CancellationPolicy/GetCancellationPolicyList`,
        data: JSON.stringify(data),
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
                RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].cancellationPolicyID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeletecancellationPolicy(event  ,\'' + data.data[key].cancellationPolicyID + '\',\'' + data.data[key].minDays + '\',\'' + data.data[key].updatelog + '\',\'' + key + '\')"></a >';

                        dataArray.push({ "minDays": data.data[key].minDays, "maxDays": data.data[key].maxDays, "depositCancellationCharges": data.data[key].depositCancellationCharges, "rentCancellationCharges": data.data[key].rentCancellationCharges, "Action": ActionToAppend });

                    }

                    $('#CancellationPolicyDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "minDays" },
                            { "data": "maxDays" },
                            { "data": "depositCancellationCharges" },
                            { "data": "rentCancellationCharges" },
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
                    $('#CancellationPolicyDatatable').hide();
                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'CancellationPolicy',
                    OperationType_Term: 'SELECT',
                    EntityName: 'res_cancellationpolicy',
                    APIName: `${baseURL}/CancellationPolicy/GetCancellationPolicyList`,
                    MethodName: 'res_cancellationpolicy_GetList',
                    Narration: 'Get List of CancellationPolicy'
                }
                actionLog(actionLogData);
            }


        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#CancellationPolicyDatatable").parent());
        }
    });

}

function openModal(cancellationPolicyID, isNew) {
    if (isNew) {
        $("#Add").addClass("display");
        $("#Edit").removeClass("display");
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyId': gePropertyID(),
        'cancellationPolicyID': cancellationPolicyID,
        'isNew': isNew
    };
    BindSkeleton('line', $("#CancellationPolicyDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/CancellationPolicy/AddCancellationPolicy',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmCpp").removeData('validator');
            $("#frmCpp").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmCpp");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            RemoveSkeleton($("#CancellationPolicyDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Contain Load Fail");
            RemoveSkeleton($("#CancellationPolicyDatatable").parent());
        }
    });
}

function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitCancellationPolicy(isSaveNew) {
    let data = $("#frmCpp").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmCpp'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let cancellationPolicyID = $("#CancellationPolicyID").val();

    if ($("#frmCpp").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewCancelationPolicy");
            $('#saveCancelationPolicy').prop('disabled', true);
        }
        else {
            showSpinner("#saveCancelationPolicy");
            $('#saveNewCancelationPolicy').prop('disabled', true);
        }
        if (cancellationPolicyID == null || cancellationPolicyID == '') {
            //showLoader();
            BindSkeleton('line', $("#CancellationPolicyDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/CancellationPolicy/InsertCancellationPolicy`,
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
                            AssociationID: res.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'CancellationPolicy',
                            OperationType_Term: 'INSERT',
                            EntityName: 'res_cancellationpolicy',
                            APIName: `${baseURL}/CancellationPolicy/InsertCancellationPolicy`,
                            MethodName: 'res_cancellationpolicy_Insert',
                            NewJSON: json,
                            Narration: 'CancellationPolicy ' + $("#MinDays").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $("#MinDays").val("");
                            $("#MaxDays").val("");
                            $("#DepositCancellationCharges").val("");
                            $("#RentCancellationCharges").val("");
                            hideSpinner("#saveNewCancelationPolicy");
                            $('#saveCancelationPolicy').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                        $('#CancellationPolicyDatatable').DataTable().clear().destroy();
                        getCancellationPolicy();
                    }
                    else {
                        if (isSaveNew) {
                            hideSpinner("#saveNewCancelationPolicy");
                            $('#saveCancelationPolicy').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveCancelationPolicy");
                            $('#saveNewCancelationPolicy').prop('disabled', false);
                        }
                        RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                        notify("error", "Error", res.message);
                    }

                    //closeModal();
                    //window.location.reload();
                },
                error: function (response) {
                    if (isSaveNew) {
                        hideSpinner("#saveNewCancelationPolicy");
                        $('#saveCancelationPolicy').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveCancelationPolicy");
                        $('#saveNewCancelationPolicy').prop('disabled', false);
                    }
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                    //hideLoader();
                }
            });
        }
        else {
            //showLoader();
            BindSkeleton('line', $("#CancellationPolicyDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/CancellationPolicy/UpdateCancellationPolicy`,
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
                    else if (data.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#CancellationPolicyID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'CancellationPolicy',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'res_cancellationpolicy',
                            APIName: `${baseURL}/Floor/UpdateFloor`,
                            MethodName: 'res_cancellationpolicy_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'CancellationPolicy ' + $("#MinDays").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            //$('#myModal form')[0].reset();
                            $("#MinDays").val("");
                            $("#MaxDays").val("");
                            $("#DepositCancellationCharges").val("");
                            $("#RentCancellationCharges").val("");
                            hideSpinner("#saveNewCancelationPolicy");
                            $('#saveCancelationPolicy').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                        $('#CancellationPolicyDatatable').DataTable().clear().destroy();
                        getCancellationPolicy();
                    }
                    else {
                        if (isSaveNew) {
                            hideSpinner("#saveNewCancelationPolicy");
                            $('#saveCancelationPolicy').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveCancelationPolicy");
                            $('#saveNewCancelationPolicy').prop('disabled', false);
                        }
                        if (data.statusValueCode != 1) {
                            errorMeassgaeAlert(cancellationPolicyID, data.message);
                        }
                        else {
                            RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                            notify("error", "Error", data.message);
                        }
                    }

                    //closeModal();
                    //window.location.reload();
                },
                error: function (response) {
                    if (isSaveNew) {
                        hideSpinner("#saveNewCancelationPolicy");
                        $('#saveCancelationPolicy').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveCancelationPolicy");
                        $('#saveNewCancelationPolicy').prop('disabled', false);
                    }
                    notify("error", "Error", response.message);
                    //hideLoader();
                    RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                }
            });
        }
    }

}

function errorMeassgaeAlert(cancellationPolicyID, message) {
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
            openModal(cancellationPolicyID, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#CancellationPolicyDatatable").parent());
            $('#CancellationPolicyDatatable').DataTable().clear().destroy();
            getCancellationPolicy();
        }
    });
}

function DeletecancellationPolicy(e, cancellationPolicyID, minDays, updateLog, rowID) {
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
            if (cancellationPolicyID != null && cancellationPolicyID != undefined && cancellationPolicyID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/CancellationPolicy/DeleteCancellationPolicy?${$.param({ "CancellationPolicyID": cancellationPolicyID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#CancellationPolicyDatatable").parent());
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
                                    AssociationID: cancellationPolicyID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'CancellationPolicy',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'res_cancellationpolicy',
                                    APIName: '`${baseURL}/CancellationPolicy/DeleteCancellationPolicy',
                                    MethodName: 'res_cancellationpolicy_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'CancellationPolicy ' + cancellationPolicyID + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                                $('#CancellationPolicyDatatable').DataTable().clear().destroy();
                                getCancellationPolicy();
                                //window.location.reload();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#CancellationPolicyDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

