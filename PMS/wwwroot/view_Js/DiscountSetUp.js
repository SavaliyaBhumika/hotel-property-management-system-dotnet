let baseURL = getBaseURL();
let tokenvalue = getToken();
$(window).on('load', function () {
    DiscountList();
});

function DiscountList() {
    BindSkeleton('line', $("#DiscountDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PageNum: 1,
        PageSize: 999
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Discount/GetDiscountList`,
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
                RemoveSkeleton($("#DiscountDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].discountID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteDiscount(event  ,\'' + data.data[key].discountID + '\',\'' + data.data[key].discountName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a >';

                        dataArray.push({ "discountCode": data.data[key].discountCode, "discountName": data.data[key].discountName, "discountAmount": data.data[key].discountAmount, "discountType_Term": data.data[key].discountType_Term, "discountTransType_Term": data.data[key].discountTransType_Term, "Action": ActionToAppend });

                    }

                    $('#DiscountDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "discountCode" },
                            { "data": "discountName" },
                            { "data": "discountAmount" },
                            { "data": "discountType_Term" },
                            { "data": "discountTransType_Term" },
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
                    $('#DiscountDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'Discount',
                    OperationType_Term: 'SELECT',
                    EntityName: 'pro_discounts',
                    APIName: `${baseURL}/Discount/GetDiscountList`,
                    MethodName: 'pro_discounts_GetList',
                    Narration: 'Get List of Discount'
                }
                actionLog(actionLogData);
            }


        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#DiscountDatatable").parent());
        }
    });
}

function openModal(discountID, isNew) {
    if (isNew) {
        $("#Add").addClass("display");
        $("#Edit").removeClass("display");
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyId': gePropertyID(),
        'discountID': discountID,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#DiscountDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/DiscountSetUp/AddDiscount',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmDiscount").removeData('validator');
            $("#frmDiscount").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmDiscount");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#DiscountDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Contain Load Fail");
            //hideLoader();
            RemoveSkeleton($("#DiscountDatatable").parent());
        }
    });
}

function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitDiscount(isSaveNew) {
    checkAmount();
    //let data = $("#frmDiscount").serialize();
    
    var selectedMonth = $("#selectedMonths").val().join(',');

    $("#ApplicableMonths").val(selectedMonth);
    serviceForm = $("#frmDiscount")[0];
    var mainForm = [serviceForm]
    var formDataObject = new FormData(); // using additional FormData object

    var newjsonobj = [].reduce.call(document.forms['frmDiscount'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);


    for (var i = 0; i < 3; i++) {
        var form = mainForm[i];
        var data = new FormData(form);
        var formValues = data.entries()
        while (!(ent = formValues.next()).done) {
            // Note the change here
            formDataObject.append(`${ent.value[0]}`, ent.value[1])
        }
    }
  
    formDataObject.append('ApplicableMonths', selectedMonth);
    
    
    let discountID = $("#DiscountID").val();
    if ($("#frmDiscount").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewDiscount");
            $('#saveDiscunt').prop('disabled', true);
        }
        else {
            showSpinner("#saveDiscunt");
            $('#saveNewDiscount').prop('disabled', true);
        }
        if (discountID == null || discountID == '') {
            BindSkeleton('line', $("#DiscountDatatable").parent());
            $.ajax({
                url: `${baseURL}/Discount/InsertDiscount`,
                type: "POST",
                data: formDataObject,
                cache: false,
                enctype: 'multipart/form-data',
                processData: false,
                contentType: false,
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
                            AssociationType_Term: 'Discount',
                            OperationType_Term: 'INSERT',
                            EntityName: 'pro_discounts',
                            APIName: `${baseURL}/Discount/InsertDiscount`,
                            MethodName: 'pro_discounts_Insert',
                            NewJSON: json,
                            Narration: 'Discount ' + $("#DiscountName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#saveNewDiscount");
                            $('#saveDiscunt').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#DiscountDatatable").parent());
                        $('#DiscountDatatable').DataTable().clear().destroy();
                        DiscountList();
                    }
                    else {
                        //hideLoader();
                        if (isSaveNew) {
                            hideSpinner("#saveNewDiscount");
                            $('#saveDiscunt').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveDiscunt");
                            $('#saveNewDiscount').prop('disabled', false);
                        }
                        RemoveSkeleton($("#DiscountDatatable").parent());
                        notify("error", "Error", res.message);
                    }
                    //closeModal();
                    //window.location.reload();
                },
                error: function (response) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewDiscount");
                        $('#saveDiscunt').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveDiscunt");
                        $('#saveNewDiscount').prop('disabled', false);
                    }
                    RemoveSkeleton($("#DiscountDatatable").parent());
                    notify("error", "Error", response.message);

                }
            });

        }
        else {
            //showLoader();
            BindSkeleton('line', $("#DiscountDatatable").parent());
            $.ajax({
                url: `${baseURL}/Discount/UpdateDiscount`,
                type: "POST",
                data: formDataObject,
                cache: false,
                enctype: 'multipart/form-data',
                processData: false,
                contentType: false,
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
                            AssociationID: $("#DiscountID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Discount',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'pro_discounts',
                            APIName: `${baseURL}/Discount/UpdateDiscount`,
                            MethodName: 'pro_discounts_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Discount ' + $("#DiscountName").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#saveNewDiscount");
                            $('#saveDiscunt').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#DiscountDatatable").parent());
                        $('#DiscountDatatable').DataTable().clear().destroy();
                        DiscountList();
                        //closeModal();
                    }
                    else {
                        //hideLoader();
                        if (isSaveNew) {
                            hideSpinner("#saveNewDiscount");
                            $('#saveDiscunt').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveDiscunt");
                            $('#saveNewDiscount').prop('disabled', false);
                        }
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(discountID, res.message);
                        }
                        else {
                            RemoveSkeleton($("#DiscountDatatable").parent());
                            notify("error", "Error", res.message);
                        }

                    }
                    //window.location.reload();
                },
                error: function (response) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewDiscount");
                        $('#saveDiscunt').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveDiscunt");
                        $('#saveNewDiscount').prop('disabled', false);
                    }
                    RemoveSkeleton($("#DiscountDatatable").parent());
                    notify("error", "Error", response.message);

                }
            });

        }
    }

}

function errorMeassgaeAlert(discountID, message) {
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
            openModal(discountID, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#DiscountDatatable").parent());
            $('#DiscountDatatable').DataTable().clear().destroy();
            DiscountList();
        }
    });
}

function DeleteDiscount(e, discountID, discountName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + discountName + "</b> ?",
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
            if (discountID != null && discountID != undefined && discountID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Discount/DeleteDiscount?${$.param({ "discountID": discountID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#DiscountDatatable").parent());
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
                                    AssociationID: discountID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'Discount',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'pro_discounts',
                                    APIName: `${baseURL}/Discount/DeleteDiscount`,
                                    MethodName: 'pro_discounts_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Discount ' + discountName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#DiscountDatatable").parent());
                                $('#DiscountDatatable').DataTable().clear().destroy();
                                DiscountList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#DiscountDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#DiscountDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function checkAmount() {
    if (!$('#IsDiscountFlat').prop("checked")) {
        $('#DiscountAmount').attr('max', '100');
    }
    else {
        $('#DiscountAmount').removeAttr('max');
    }
}