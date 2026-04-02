//let baseURL = getBaseURL();
//let tokenvalue = getToken();




function openGoodsreceivedModel(isNew) {
    let data = {
        'companyId': getCompanyID(),
        'propertyid': gePropertyID(),
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: `/housekeeping/StockManagement/Goodsreceived`,
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#openGoodsreceivedeorder').html(data);
            $("#openGoodsreceivedeorder").modal('show');
            $("#frmgoodsreceive").removeData('validator');
            $("#frmgoodsreceive").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmgoodsreceive");
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closehGoodsreceivedModal() {
    $('#openGoodsreceivedeorder').html('');
    $("#openGoodsreceivedeorder").modal('hide');
}

function selectAllcheck() {
    let dataArray = $("#GoodsreceivPurchaseorderTable tbody").find('tr');
    let lenth = parseInt(dataArray.length);
    if ($('#selectAll').is(":checked")) {
        for (var i = 0; i <= lenth; i++) {
            $('#itemcecheck_' + i).prop('checked', true);
            $('#itemno_' + i).removeAttr("disabled");
            $('#itemno_' + i).focus();
        }
    }
    else {
        for (var i = 0; i <= lenth; i++) {
            $('#itemcecheck_' + i).prop('checked', false);
            $('#itemno_' + i).attr("disabled", "disabled");
        }
    }
}


function handleClick(key) {
    if ($('#itemcecheck_' + key).prop('checked')) {
        $('#itemno_' + key).removeAttr("disabled");
        $('#itemno_' + key).focus();
    }
    else {
        $('#itemno_' + key).attr("disabled", "disabled");
    }
}

function refreshTable() {
    var PurchaseOrderId = $("#goodsreceiv_PurchaseOrderID").val();
    GoodsreceivPurchaseorderList(PurchaseOrderId);
}


function GoodsreceivPurchaseorderList(PurchaseOrderId) {

    BindSkeleton('line', $("#GoodsreceivPurchaseorderTable").parent());

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PurchaseOrderId: PurchaseOrderId,

    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Purchaseorder/GetpurchaseorderdetailList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            RemoveSkeleton($("#GoodsreceivPurchaseorderTable").parent());
            if (data != null && data.data.length > 0) {
                var dataArray = [];
                for (key in data.data) {
                    var ActionToAppend = "";
                    ActionToAppend += '<input type="checkbox" id="itemcecheck_' + key + '" type="checkbox"  onclick=handleClick(\'' + key + '\');>';
                    var ActionToqty = "";
                    ActionToqty += '<input type = "number" id="itemno_' + key +'" values="0" disabled=disabled>';
                    dataArray.push({
                        "Action": ActionToAppend,
                        "itemID": data.data[key].itemID,
                        "itemName": data.data[key].itemName,
                        "qty": data.data[key].qty,
                        "totalqty": ActionToqty,
                        "rate": data.data[key].rate,
                        "tax": data.data[key].tax,
                        "total": data.data[key].total,
                    });
                }

                $('#GoodsreceivPurchaseorderTable').DataTable({
                    data: dataArray,
                    columns: [
                        { "data": "Action" },
                        { "data": "itemID", "className": "hide" },
                        { "data": "itemName" },
                        { "data": "qty" },
                        { "data": "totalqty" },
                        { "data": "rate" },
                        { "data": "tax" },
                        { "data": "total" },
                    ],
                    retrieve: true
                });
            }
            else {
                $('#GoodsreceivPurchaseorderTable').hide();

                $('#norecoadpage').removeClass('hide');
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#GoodsreceivPurchaseorderTable").parent());
        }
    });
}
function SubmitForm() {
    var formDataObject = new FormData();
    let itemList = [];
    $("#GoodsreceivPurchaseorderTable tbody tr").each(function () {
        if ($(this).find("td:eq(0) input").is(':checked')) {
            let ItemID = $(this).find("td:eq(1)").text();
            let ItemName = $(this).find("td:eq(2)").text();
            let qty = $(this).find("td:eq(3)").text();
            let ReceivedQty = $(this).find("td:eq(4) input").val();
            let rate = $(this).find("td:eq(5)").text();
            let tax = $(this).find("td:eq(6)").text();
            let total = $(this).find("td:eq(7)").text();
            let addWarehouse = {
                "ItemID": ItemID, "ItemName": ItemName, "qty": qty, "ReceivedQty": ReceivedQty, "rate": rate, "tax": tax, "total": total
            };
            itemList.push(addWarehouse);
        }
    });
    for (var j = 0; j < itemList.length; j++) {
        formDataObject.append('goodsreceivedetail[' + j + '].ItemID', itemList[j].ItemID);
        formDataObject.append('goodsreceivedetail[' + j + '].OrderedQty', itemList[j].qty);
        formDataObject.append('goodsreceivedetail[' + j + '].ReceivedQty', itemList[j].ReceivedQty);
        //formDataObject.append('goodsreceivedetail[' + j + '].OrderedQty', itemList[j].qty);
        //formDataObject.append('goodsreceivedetail[' + j + '].GrossAmt', itemList[j].tax);
        // formDataObject.append('goodsreceivedetail[' + j + '].TAX', itemList[j].total);
    }
    formDataObject.append('goodsreceiv.ID', $("#goodsreceiv_ID").val());
    formDataObject.append('goodsreceiv.PurchaseOrderID', $("#goodsreceiv_PurchaseOrderID").val());


    if ($("#frmgoodsreceive").valid()) {
        if ($("#misGeneralBil_MiscExpenseBillID").val() == null || $("#misGeneralBil_MiscExpenseBillID").val() == '') {
            $.ajax({
                type: "POST",
                url: `${baseURL}/Purchaseorder/InsertGoodsreceived`,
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
                    showSwitchDashboardSpinner("#btn_save");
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
                            AssociationType_Term: 'goodsreceived',
                            OperationType_Term: 'INSERT',
                            EntityName: 'inv_goodsreceived',
                            APIName: `${baseURL}/Purchaseorder/InsertGoodsreceived`,
                            MethodName: 'InsertGoodsreceived',
                            Narration: 'goodsreceived ' + itemList + ' is Inserted'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");
                        $('#openGoodsreceivedeorder').html('');
                        $("#openGoodsreceivedeorder").modal('hide');
                        notify("success", "Success", res.message);
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    hideSpinner("#btn_save");
                }
            });

        }
        else {
            $.ajax({
                type: "POST",
                url: `${baseURL}/HkpWidget/UpdateGeneralBill`,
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
                    showSwitchDashboardSpinner("#btn_save");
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
                            AssociationType_Term: 'MiscExpenseBill',
                            OperationType_Term: 'Update',
                            EntityName: 'acc_MiscExpenseBill',
                            APIName: `${baseURL}/HkpWidget/UpdateGeneralBill`,
                            MethodName: 'acc_Update_GeneralBill',
                            Narration: 'MiscExpenseBill ' + $("#misGeneralBil_VendorName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");
                        $('#openGoodsreceivedeorder').html('');
                        $("#openGoodsreceivedeorder").modal('hide');
                        notify("success", "Success", res.message);
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    hideSpinner("#btn_save");
                }
            });
        }

    }

}


