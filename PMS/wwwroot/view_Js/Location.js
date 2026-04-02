let baseURL = getBaseURL();
let tokenvalue = getToken();


$(window).on('load', function () {
    LocationList();
});

function LocationList() {
    BindSkeleton('line', $("#TransactionPointDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/TransactionPoint/GetTransactionPointList`,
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
                RemoveSkeleton($("#TransactionPointDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].transactionPointID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteTransactionPoint(event  ,\'' + data.data[key].transactionPointID + '\',\'' + data.data[key].transactionPointName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/
                        dataArray.push({ "transactionPointName": data.data[key].transactionPointName, "location_Term": data.data[key].location_Term, "Action": ActionToAppend });

                    }

                    $('#TransactionPointDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "transactionPointName" },
                            {
                                "data": "location_Term",
                                className: "type-width"
                            },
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
                    $('#TransactionPointDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'TransactionPoint',
                    OperationType_Term: 'SELECT',
                    EntityName: 'acc_transactionpoints',
                    APIName: `${baseURL}/TransactionPoint/GetTransactionPointList`,
                    MethodName: 'acc_transactionpoints_GetList',
                    Narration: 'Get List of transactionpoints'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#TransactionPointDatatable").parent());
        }
    });
}

function DeleteTransactionPoint(e, transactionPointID, transactionPointName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + transactionPointName + "</b> ?",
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
            if (transactionPointID != null && transactionPointID != undefined && transactionPointID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/TransactionPoint/DeleteTransactionPoint?${$.param({ "TransactionPointId": transactionPointID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#TransactionPointDatatable").parent());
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
                                    AssociationID: transactionPointID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'TransactionPoint',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'acc_transactionpoints',
                                    APIName: `${baseURL}/TransactionPoint/DeleteTransactionPoint`,
                                    MethodName: 'acc_transactionpoints_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'transactionPointName ' + transactionPointName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#TransactionPointDatatable").parent());
                                $('#TransactionPointDatatable').DataTable().clear().destroy();
                                LocationList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#TransactionPointDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#TransactionPointDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function openModal(transactionPointID, isNew) {
    if (isNew) {
        $("#Add").addClass("display");
        $("#Edit").removeClass("display");
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'transactionPointID': transactionPointID,
        'propertyId': gePropertyID(),
        'isNew': isNew
    };
    // showLoader();
    BindSkeleton('line', $("#TransactionPointDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/Location/LocationPoint',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmLocation").removeData('validator');
            $("#frmLocation").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmLocation");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#TransactionPointDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Contain Load Fail");
            //hideLoader();
            RemoveSkeleton($("#TransactionPointDatatable").parent());
        }
    });
}

function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitLocation(isSaveNew) {
    let data = $("#frmLocation").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmLocation'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let transactionPointID = $("#TransactionPointID").val();
    if ($("#frmLocation").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewLocation");
            $('#saveLocation').prop('disabled', true);
        }
        else {
            showSpinner("#saveLocation");
            $('#saveNewLocation').prop('disabled', true);
        }
        if (transactionPointID == null || transactionPointID == '') {
            //showLoader();
            BindSkeleton('line', $("#TransactionPointDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/TransactionPoint/InsertTransactionPoint`,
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
                            AssociationType_Term: 'TransactionPoint',
                            OperationType_Term: 'INSERT',
                            EntityName: 'acc_transactionpoints',
                            APIName: `${baseURL}/TransactionPoint/InsertTransactionPoint`,
                            MethodName: 'acc_transactionpoints_Insert',
                            NewJSON: json,
                            Narration: 'TransactionPoint ' + $("#TransactionPointName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $("#TransactionPointName").val("");
                            $("#TermName").val("");
                            $("#MapTransPointName_Term").val("");
                            hideSpinner("#saveNewLocation");
                            $('#saveLocation').prop('disabled', false);
                        }
                        else {
                            closeModal();
                        }
                        //hideLoader();
                        //window.location.reload();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#TransactionPointDatatable").parent());
                        $('#TransactionPointDatatable').DataTable().clear().destroy();
                        LocationList();
                    }
                    else {
                        if (isSaveNew) {
                            hideSpinner("#saveNewLocation");
                            $('#saveLocation').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveLocation");
                            $('#saveNewLocation').prop('disabled', false);
                        }
                        //hideLoader();
                        RemoveSkeleton($("#TransactionPointDatatable").parent());
                        notify("error", "Error", res.message);
                    }
                },
                error: function (response) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewLocation");
                        $('#saveLocation').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveLocation");
                        $('#saveNewLocation').prop('disabled', false);
                    }
                    RemoveSkeleton($("#TransactionPointDatatable").parent());
                    notify("error", "Error", res.message);

                }
            });

        }
        else {
            $.ajax({
                type: "POST",
                url: `${baseURL}/TransactionPoint/UpdateTransactionPoint`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                cache: false,
                beforeSend: function () {
                    //showLoader();
                    BindSkeleton('line', $("#TransactionPointDatatable").parent());
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#TransactionPointID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'TransactionPoint',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'acc_transactionpoints',
                            APIName: `${baseURL}/TransactionPoint/UpdateTransactionPoint`,
                            MethodName: 'acc_transactionpoints_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'TransactionPoint ' + $("#TransactionPointName").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                           // $('#myModal form')[0].reset();
                            $("#TransactionPointName").val("");
                            $("#TermName").val("");
                            $("#MapTransPointName_Term").val("");
                            hideSpinner("#saveNewLocation");
                            $('#saveLocation').prop('disabled', false);
                        }
                        else {
                            closeModal();
                        }
                        notify("success", "Success", res.message);
                        //window.location.reload();
                        //hideLoader();
                        RemoveSkeleton($("#TransactionPointDatatable").parent());
                        $('#TransactionPointDatatable').DataTable().clear().destroy();
                        LocationList();
                    }
                    else {
                        //hideLoader();
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(transactionPointID, res.message);
                        }
                        else {
                            RemoveSkeleton($("#TransactionPointDatatable").parent());

                            notify("error", "Error", res.message);
                        }
                        if (isSaveNew) {
                            hideSpinner("#saveNewLocation");
                            $('#saveLocation').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveLocation");
                            $('#saveNewLocation').prop('disabled', false);
                        }
                    }
                },
                error: function (response) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewLocation");
                        $('#saveLocation').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveLocation");
                        $('#saveNewLocation').prop('disabled', false);
                    }
                    RemoveSkeleton($("#TransactionPointDatatable").parent());
                    notify("error", "Error", response.message);
                }
            });

        }
    }

}

function errorMeassgaeAlert(transactionPointID, message) {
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
            openModal(transactionPointID, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#TransactionPointDatatable").parent());
            $('#TransactionPointDatatable').DataTable().clear().destroy();
            LocationList();
        }
    });
}