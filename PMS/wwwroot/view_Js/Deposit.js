let baseURL = getBaseURL();
let tokenvalue = getToken();

$(window).on('load', function () {
    DepositList();
});

function DepositList() {
    BindSkeleton('line', $("#DepositDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 10
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Deposit/GetDepositList`,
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
                RemoveSkeleton($("#DepositDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].depositID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteDeposit( event  ,\'' + data.data[key].depositID + '\',\'' + data.data[key].depositName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/
                        dataArray.push({ "depositName": data.data[key].depositName, "depositAmount": data.data[key].depositAmount, "depositType_Term": data.data[key].depositType_Term, "Action": ActionToAppend });

                    }

                    $('#DepositDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "depositName" },
                            { "data": "depositAmount" },
                            { "data": "depositType_Term" },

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
                    $('#DepositDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                    //Error: Message = "no recoad found";

                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'Deposit',
                    OperationType_Term: 'SELECT',
                    EntityName: 'acc_deposit',
                    APIName: `${baseURL}/Deposit/GetDepositList`,
                    MethodName: 'acc_deposit_GetList',
                    Narration: 'Get List of Deposit'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            //toastr.error('Error', response);
            //hideLoader();
            RemoveSkeleton($("#DepositDatatable").parent());
            notify("error", "Error", response.message);

        }
    });
}

function DeleteDeposit(e, depositID, depositeName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + depositeName + "</b> ?",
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
            if (depositID != null && depositID != undefined && depositID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Deposit/DeleteDeposit?${$.param({ "DepositId": depositID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#DepositDatatable").parent());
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
                                    AssociationID: depositID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'Deposit',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'acc_deposit',
                                    APIName: `${baseURL}/Deposit/DeleteDeposit`,
                                    MethodName: 'acc_deposit_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'depositeName ' + depositeName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#DepositDatatable").parent());
                                $('#DepositDatatable').DataTable().clear().destroy();
                                DepositList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#DepositDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#DepositDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function openModal(depositID, isNew) {
    if (isNew) {
        $("#Add").addClass("display");
        $("#Edit").removeClass("display");
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'depositID': depositID,
        'propertyId': gePropertyID(),
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#DepositDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/Deposit/AddDeposit',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmDeposit").removeData('validator');
            $("#frmDeposit").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmDeposit");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#DepositDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Contain Load Fail");
            //hideLoader();
            RemoveSkeleton($("#DepositDatatable").parent());
        }
    });
}

function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitDeposit(isSaveNew) {
    let data = $("#frmDeposit").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmDeposit'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let depositID = $("#DepositID").val();
    if ($("#frmDeposit").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewDeposit");
            $('#saveDeposit').prop('disabled', true);
        }
        else {
            showSpinner("#saveDeposit");
            $('#saveNewDeposit').prop('disabled', true);
        }
        if (depositID == null || depositID == '') {
            //showLoader();
            BindSkeleton('line', $("#DepositDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Deposit/InsertDeposit`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                cache: false,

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
                            AssociationType_Term: 'Deposit',
                            OperationType_Term: 'INSERT',
                            EntityName: 'acc_deposit',
                            APIName: `${baseURL}/Deposit/InsertDeposit`,
                            MethodName: 'acc_deposit_Insert',
                            NewJSON: json,
                            Narration: 'Deposit ' + $("#DepositID").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#saveNewDeposit");
                            $('#saveDeposit').prop('disabled', false);
                        }
                        else {
                            closeModal();
                        }
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#DepositDatatable").parent());
                        $('#DepositDatatable').DataTable().clear().destroy();
                        DepositList();
                    }
                    else {
                        //hideLoader();
                        if (isSaveNew) {
                            hideSpinner("#saveNewDeposit");
                            $('#saveDeposit').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveDeposit");
                            $('#saveNewDeposit').prop('disabled', false);
                        }
                        RemoveSkeleton($("#DepositDatatable").parent());
                        notify("error", "Error", res.message);
                    }
                },
                error: function (response) {
                    if (isSaveNew) {
                        hideSpinner("#saveNewDeposit");
                        $('#saveDeposit').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveDeposit");
                        $('#saveNewDeposit').prop('disabled', false);
                    }
                    notify("error", "Error", response.message);
                    //hideLoader();
                    RemoveSkeleton($("#DepositDatatable").parent());
                }
            });

        }
        else {
            //showLoader();
            BindSkeleton('line', $("#DepositDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Deposit/UpdateDeposit`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                cache: false,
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
                            AssociationID: $("#DepositID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Deposit',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'acc_deposit',
                            APIName: `${baseURL}/Deposit/UpdateDeposit`,
                            MethodName: 'acc_deposit_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Deposit ' + $("#DepositID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        //hideLoader();
                        //closeModal();
                        //window.location.reload();
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#saveNewDeposit");
                            $('#saveDeposit').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#DepositDatatable").parent());
                        $('#DepositDatatable').DataTable().clear().destroy();
                        DepositList();
                    }

                    else {
                        //hideLoader();
                        if (isSaveNew) {
                            hideSpinner("#saveNewDeposit");
                            $('#saveDeposit').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveDeposit");
                            $('#saveNewDeposit').prop('disabled', false);
                        }
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(depositID, res.message);
                        }
                        else {
                            RemoveSkeleton($("#DepositDatatable").parent());
                            notify("error", "Error", res.message);
                        }

                    }
                },
                error: function () {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewDeposit");
                        $('#saveDeposit').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveDeposit");
                        $('#saveNewDeposit').prop('disabled', false);
                    }
                    RemoveSkeleton($("#DepositDatatable").parent());
                    notify("error", "Error", response.message);

                }
            });

        }
    }

}

function errorMeassgaeAlert(depositID, message) {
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
            openModal(depositID, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#DepositDatatable").parent());
            $('#DepositDatatable').DataTable().clear().destroy();
            DepositList();
        }
    });
}