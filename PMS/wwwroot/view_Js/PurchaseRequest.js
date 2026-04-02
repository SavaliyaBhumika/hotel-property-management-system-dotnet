
let baseURL = getBaseURL();
let tokenvalue = getToken();
let RowId = 0;
function redirectToPurchaseRequestList() {
    window.location.href = "../StockManagement/PurchaseRequestList";
}

$(document).ready(function () {
    PurchaseList();
});



function PurchaseList() {
    BindSkeleton('line', $("#PurchaseRequestTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Purchaserenots/GetPurchaserenotsList`,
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
                RemoveSkeleton($("#PurchaseRequestTable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        if (data.data[key].isDefault != true) {
                            ActionToAppend += '<a class="btn table-btns table-update-button" onclick="purchaserequestModel(\'' + data.data[key].prnid + '\',\'' + false + '\')"></a>';
                            ActionToAppend += '<a class="btn table-btns table-delete-button" id = "itemObject_' + key + '" data - itemObject=' + JSON.stringify(data.data[key].trim) + '  onclick = "DeletePurchasere(event,\'' + data.data[key].prnid + '\',\'' + data.data[key].prnNo + '\',\'' + key + '\')" ></a > ';
                        }
                        dataArray.push({ "prnNo": data.data[key].prnNo, "location_Term": data.data[key].location_Term, "priority_Term": data.data[key].priority_Term, "Action": ActionToAppend });

                    }

                    $('#PurchaseRequestTable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "prnNo" },
                            { "data": "location_Term" },
                            { "data": "priority_Term" },
                            {
                                "data": "Action",
                                className: "text-align-right",
                                orderable: false
                            }
                        ],
                        retrieve: true
                    });
                }
                else {
                    $('#PurchaseRequestTable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'Purchaserenots',
                    OperationType_Term: 'SELECT',
                    EntityName: 'acc_Purchaserenots',
                    APIName: `${baseURL}/Purchaserenots/GetPurchaserenotsList`,
                    MethodName: 'GetPurchaserenotsList',
                    Narration: 'Get Purchaserenots List'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#PurchaseRequestTable").parent());
        }
    });
}

function purchaserequestModel(prnid, isNew) {
    BindSkeleton('line', $("#PurchaseRequestTable").parent());
    let data = {
        'companyId': getCompanyID(),
        'propertyid': gePropertyID(),
        'PrnID': prnid,
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: `/housekeeping/StockManagement/PurchaseRequest`,
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#openmodel').html(data);
            $("#openmodel").modal('show');
            $("#frmPurchaseRequest").removeData('validator');
            $("#frmPurchaseRequest").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmPurchaseRequest");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            $('.datepicker').datepicker({
                format: getDateFormat(),
                todayHighlight: true,
                weekStart: 0,
                autoclose: true,
                multidate: false,
                minView: 2,
                pickTime: false,
            });
            $(".datepicker").datepicker("update", new Date());
            RowId = $("#tblPurchaser tbody").find('tr').length;
            RemoveSkeleton($("#PurchaseRequestTable").parent());
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            RemoveSkeleton($("#PurchaseRequestTable").parent());
        }
    });
}

function closePurchaseRequestModal() {
    $('#openmodel').html('');
    $("#openmodel").modal('hide');
}



function addNewRecord() {
    if ($("#qty").val() == '' || $("#itemId").val() == '' || $("#Purchaseredetail_UOM_Term").val() == '') {
        notify("error", "Error", "Please Fill Value");
        return false;
    }
    if ($("#qty").val() <= 0) {
        notify("error", "Error", "Qty Value is Greater Than 0");
        $("#qty").focus();
        return false;
    }
    let ActionToAppend = '';
    ActionToAppend += '<a id="delete" class="btn table-btns table-delete-button" onclick ="deleteRaw(\'' + RowId + '\')"></a >';

    let newRaw = '';
    newRaw += '<tr id="RowId_' + RowId + '"><td class="hide" id="itemId_' + RowId + '">' + $("#itemId").val() + '</td><td id="itemName_' + RowId + '">' + $("#itemId").find(':selected').attr('itemName') + '</td>';
    newRaw += '<td id = "tex_' + RowId + '" > ' + $("#tex").val() + '</td > ';
    newRaw += '<td id = "qty_' + RowId + '" > ' + $("#qty").val() + '</td > ';
    newRaw += '<td id = "Purchaseredetail_UOM_Term_' + RowId + '" > ' + $("#Purchaseredetail_UOM_Term").val() + '</td > ';
    newRaw += '<td > ' + ActionToAppend + '</td> ';
    newRaw += '</tr> ';
    $("#tblPurchaser").append(newRaw);
    RowId = RowId + 1;

    $("#itemId").val('');
    $("#tex").val('');
    $("#qty").val('');
    $("#Purchaseredetail_UOM_Term").val('');
}

function deleteRaw(rowno) {
    $("#RowId_" + rowno).remove();
}

function SavePurchasere() {

    var formDataObject = new FormData();
    let itemList = [];
    let dataArray = $("#tblPurchaser").find('tr');
    let lenth = parseInt(dataArray.length);

    for (var i = 0; i <= lenth; i++) {
        if ($("#itemId_" + i).text() != '') {
            let ItemID = $("#itemId_" + i).text().trim();
            let ItemName = $("#itemName_" + i).text().trim();
            let TAX = $("#tex_" + i).text().trim();
            let Qty = $("#qty_" + i).text().trim();
            let UOM_Term = $("#Purchaseredetail_UOM_Term_" + i).text().trim();
            let addWarehouse = { "ItemID": ItemID, "ItemName": ItemName, "TAX": TAX, "Qty": Qty, "UOM_Term": UOM_Term };
            itemList.push(addWarehouse);
        }
    }
    var newjsonobj = [].reduce.call(document.forms['frmPurchaseRequest'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;

    var jsonarre = [];
    jsonarre.push(newjsonobj);
    var json = JSON.stringify(jsonarre);

    for (var j = 0; j < itemList.length; j++) {

        formDataObject.append('Purchaseredetail[' + j + '].ItemID', itemList[j].ItemID);
        formDataObject.append('Purchaseredetail[' + j + '].ItemName', itemList[j].ItemName);
        formDataObject.append('Purchaseredetail[' + j + '].RequestNote', itemList[j].TAX);
        formDataObject.append('Purchaseredetail[' + j + '].Qty', itemList[j].Qty);
        formDataObject.append('Purchaseredetail[' + j + '].UOM_Term', itemList[j].UOM_Term);
    }

    formDataObject.append('Purchasere.PRNID', $("#Purchasere_PRNID").val());
    formDataObject.append('Purchasere.PRNNo', $("#Purchasere_PRNNo").val());
    formDataObject.append('Purchasere.Location_Term', $("#Purchasere_Location_Term").val());
    formDataObject.append('Purchasere.RequestedOn', $("#Purchasere_RequestedOn").val());
    formDataObject.append('Purchasere.ApprovedOn', $("#Purchasere_ApprovedOn").val());
    formDataObject.append('Purchasere.Priority_Term', $("#Purchasere_Priority_Term").val());


    if ($("#frmPurchaseRequest").valid()) {
        if ($("#Purchasere_PRNID").val() == null || $("#Purchasere_PRNID").val() == '') {
            $.ajax({
                type: "POST",
                url: `${baseURL}/Purchaserenots/InsertPurchaserenots`,
                dataType: 'json',
                enctype: 'multipart/form-data',
                processData: false,
                contentType: false,
                cache: false,
                data: formDataObject,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_Purchasere_save");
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
                            AssociationType_Term: 'Purchaserenots',
                            OperationType_Term: 'INSERT',
                            EntityName: 'acc_purchaserequestnote',
                            APIName: `${baseURL}/Purchaserenots/InsertPurchaserenots`,
                            MethodName: 'acc_deposit_Insert',
                            Narration: 'Purchaserenots ' + $("#Purchasere_PRNNo").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_Purchasere_save");
                        $('#openmodel').html('');
                        $("#openmodel").modal('hide');
                        notify("success", "Success", res.message);
                        redirectToPurchaseRequestList()
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_Purchasere_save");
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    hideSpinner("#btn_Purchasere_save");
                }
            });

        }
        else {
            $.ajax({
                type: "POST",
                url: `${baseURL}/Purchaserenots/UpdatePurchaserenots`,
                dataType: 'json',
                enctype: 'multipart/form-data',
                processData: false,
                contentType: false,
                cache: false,
                data: formDataObject,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_Purchasere_save");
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
                            AssociationType_Term: 'UpdatePurchaserenots',
                            OperationType_Term: 'Update',
                            EntityName: 'acc_purchaserequestnote',
                            APIName: `${baseURL}/Purchaserenots/UpdatePurchaserenots`,
                            MethodName: 'acc_Update_GeneralBill',
                            Narration: 'UpdatePurchaserenots ' + $("#Purchasere_PRNNo").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_Purchasere_save");
                        closePurchaseRequestModal();
                        notify("success", "Success", res.message);
                        redirectToPurchaseRequestList()
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_Purchasere_save");
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    hideSpinner("#btn_Purchasere_save");
                }
            });
        }

    }

}


function DeletePurchasere(e, prnid, prnNo, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + prnNo + "</b> ?",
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
            if (prnid != null && prnid != undefined && prnid != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Purchaserenots/DeletePurchaserenots?${$.param({ "Prnid": prnid })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        showLoader();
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
                                    AssociationID: prnid,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'purchaserequestnote',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'acc_purchaserequestnote',
                                    APIName: `${baseURL}/Purchaserenots/DeletePurchaserenots`,
                                    MethodName: 'acc_purchaserequestnote_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'purchaserequestnote_Delete ' + prnNo + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                window.location.reload();
                            }

                            else {
                                hideLoader();
                                notify("error", "Error", res.message);
                            }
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