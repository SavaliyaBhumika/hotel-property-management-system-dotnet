let baseURL = getBaseURL();
let tokenvalue = getToken();

let RowId = 0;
$(document).ready(function () {
    PurchaseorderList();
});


function redirectToPurchaseorderList() {
    window.location.href = "../StockManagement/PurchaseorderList";
}

function PurchaseorderList() {
    BindSkeleton('line', $("#PurchaseorderListTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Purchaseorder/GetPurchaseorderList`,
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
                RemoveSkeleton($("#PurchaseorderListTable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        if (data.data[key].isDefault != true) {
                            ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openPurchaseModel(\'' + data.data[key].purchaseOrderID + '\',\'' + false + '\')"></a>';
                            ActionToAppend += '<a class="btn table-btns table-delete-button" id = "itemObject_' + key + '" data - itemObject=' + JSON.stringify(data.data[key].trim) + '  onclick = "DeleteBill(event,\'' + data.data[key].purchaseOrderID + '\',\'' + data.data[key].vendorName + '\',\'' + key + '\')" ></a > ';
                        }
                        dataArray.push({ "purchaseOrderNo": data.data[key].purchaseOrderNo, "vendorName": data.data[key].vendorName,"Action": ActionToAppend });

                    }

                    $('#PurchaseorderListTable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "purchaseOrderNo" },
                            { "data": "vendorName" },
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
                    $('#PurchaseorderListTable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'PurchaseorderList',
                    OperationType_Term: 'SELECT',
                    EntityName: 'acc_MiscExpenseBill',
                    APIName: `${baseURL}/HkpWidget/GetMiscExpenseBillList`,
                    MethodName: 'acc_GeneralBillList',
                    Narration: 'Get Purchaseorder List'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#PurchaseorderListTable").parent());
        }
    });
}


function openPurchaseModel(purchaseOrderID, isNew) {
    BindSkeleton('line', $("#PurchaseorderListTable").parent());
    let data = {
        'companyId': getCompanyID(),
        'propertyid': gePropertyID(),
        'purchaseOrderID': purchaseOrderID,
        // 'updateLog': updateLog,
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: `/housekeeping/StockManagement/Purchaseorder`,
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#openPurchaseorder').html(data);
            $("#openPurchaseorder").modal('show');
            $("#frmGeneralBil").removeData('validator');
            $("#frmGeneralBil").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmGeneralBil");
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
            RowId = $("#tblPurchaserorder tbody").find('tr').length;
            RemoveSkeleton($("#PurchaseorderListTable").parent());
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            RemoveSkeleton($("#PurchaseorderListTable").parent());
        }
    });
}

function closePurchaseorderModal() {
    $('#openPurchaseorder').html('');
    $("#openPurchaseorder").modal('hide');
}

function getTax() {
    $("#rate").val($("#itemId").find(':selected').attr('amount'));
    $("#tex").val($("#itemId").find(':selected').attr('tax'));
}

function addNewRecord() {
    if ($("#qty").val() == '' || $("#rate").val() == '' || $("#tex").val() == '' || $("#itemId").val() == '') {
        notify("error", "Error", "Please Fill Value");
        return false;
    }
    if ($("#qty").val() <= 0) {
        notify("error", "Error", "qty Value is Greater Than 0");
        $("#qty").focus();
        return false;
    }
    let sum = (parseFloat($("#rate").val()) + parseFloat($("#tex").val())) * parseInt($("#qty").val());
    let ActionToAppend = '';
    ActionToAppend += '<a id="delete" class="btn table-btns table-delete-button" onclick ="deleteRaw(\'' + RowId + '\')"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/

    let newRaw = '';
    newRaw += '<tr id="RowId_' + RowId + '"><td class="hide" id="itemId_' + RowId + '">' + $("#itemId").val() + '</td><td id="itemName_' + RowId + '">' + $("#itemId").find(':selected').attr('itemName') + '</td>';
    newRaw += '<td id = "qty_' + RowId + '" > ' + $("#qty").val() + '</td > ';
    newRaw += '<td id = "rate_' + RowId + '" > ' + parseFloat($("#rate").val()) + '</td > ';
    newRaw += '<td id = "tex_' + RowId + '" > ' + parseFloat($("#tex").val()) + '</td > ';
    newRaw += '<td id = "ItemDetail_' + RowId + '" > ' + $("#ItemDetail").val() + '</td > ';
    newRaw += '<td id="total_' + RowId + '" data-total-amt="' + sum + '">' + sum + '</td>';
    newRaw += '<td > ' + ActionToAppend + '</td> ';
    newRaw += '</tr> ';
    $("#tblPurchaserorder").append(newRaw);
    RowId = RowId + 1;

 
    //$('#tblPurchaserorder tr td[data-total-amt]').each(function () {
    //    parseFloat($("#total").text(parseFloat(sum)));
    //});
    //var old = parseFloat(($("#total").text() == '') ? '0.00' : $("#total").text());
    var alltotal = parseFloat(($("#total").text() == '') ? '0.00' : $("#total").text());

   
        alltotal = alltotal + parseFloat(sum);
    

    $("#total").text(parseFloat(alltotal));


    $("#itemId").val('');
    $("#qty").val('');
    $("#rate").val(1);
    $("#tex").val('');
}
function deleteRaw(rowno) {
    let totalvalue = $("#total_" + rowno).text();
    var existingvalue = $("#total").text();
    $("#total").text(parseFloat(existingvalue) - parseFloat(totalvalue));
    $("#RowId_" + rowno).remove();

}


function SubmitForm() {

    var formDataObject = new FormData();
    let itemList = [];
    let dataArray = $("#tblPurchaserorder").find('tr');
    let lenth = parseInt(dataArray.length);

    for (var i = 0; i <= lenth; i++) {
        if ($("#itemId_" + i).text() != '') {
            let ItemID = $("#itemId_" + i).text().trim();
            let Qty = $("#qty_" + i).text().trim();
            let Rate = $("#rate_" + i).text().trim();
            let TAX = $("#tex_" + i).text().trim();
            let itemtdetail = $("#ItemDetail_" + i).text().trim();
            let total = $("#total_" + i).text();
            let addWarehouse = { "ItemID": ItemID, "Qty": Qty, "Rate": Rate, "TAX": TAX, "itemtdetail": itemtdetail, "total": total};
            itemList.push(addWarehouse);
        }
    }
    for (var j = 0; j < itemList.length; j++) {
        formDataObject.append('Prodetail[' + j + '].ItemID', itemList[j].ItemID);
        formDataObject.append('Prodetail[' + j + '].Qty', itemList[j].Qty);
        formDataObject.append('Prodetail[' + j + '].Rate', itemList[j].Rate);
        formDataObject.append('Prodetail[' + j + '].TAX', itemList[j].TAX);
        formDataObject.append('Prodetail[' + j + '].ItemDetail', itemList[j].itemtdetail);
        formDataObject.append('Prodetail[' + j + '].Total', itemList[j].total);
    }
    formDataObject.append('Pro.PurchaseOrderID', $("#Pro_PurchaseOrderID").val());
    formDataObject.append('Pro.VendorID', $("#Pro_VendorID").val());
    formDataObject.append('Pro.VendorName', $("#Pro_VendorName").val());
    formDataObject.append('Pro.PurchaseOrderDate', $("#Pro_PurchaseOrderDate").val());
    formDataObject.append('Pro.PurchaseOrderNo', $("#Pro_PurchaseOrderNo").val());
    formDataObject.append('Pro.Status_Term', $("#Pro_Status_Term").val());
    //formDataObject.append('misGeneralBil.BillAmt', (!isNaN(parseFloat($("#total").text())) ? parseFloat($("#total").text()) : 0));
   

    if ($("#frmPurchaseorder").valid()) {
        if ($("#Pro_PurchaseOrderID").val() == null || $("#Pro_PurchaseOrderID").val() == '') {
            $.ajax({
                type: "POST",
                url: `${baseURL}/Purchaseorder/InsertPurchaseorder`,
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
                            AssociationType_Term: 'InsertPurchaseorder',
                            OperationType_Term: 'INSERT',
                            EntityName: 'acc_purchaseorder',
                            APIName: `${baseURL}/Purchaseorder/InsertPurchaseorder`,
                            MethodName: 'InsertPurchaseorder',
                            Narration: 'Purchaseorder ' + $("#Pro_VendorName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        $('#openPurchaseorder').html('');
                        $("#openPurchaseorder").modal('hide');
                        notify("success", "Success", res.message);
                        redirectToPurchaseorderList()
                    }
                    else {
                        notify("error", "Error", res.message);
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                }
            });

        }
        else {
            $.ajax({
                type: "POST",
                url: `${baseURL}/Purchaseorder/UpdatePurchaseorder`,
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
                            AssociationType_Term: 'purchaseorder',
                            OperationType_Term: 'Update',
                            EntityName: 'acc_purchaseorder',
                            APIName: `${baseURL}/HkpWidget/UpdateGeneralBill`,
                            MethodName: 'acc_Update_purchaseorder',
                            Narration: 'purchaseorder ' + $("#Pro_VendorName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_save");
                        $('#openPurchaseorder').html('');
                        $("#openPurchaseorder").modal('hide');
                        notify("success", "Success", res.message);
                        redirectToPurchaseorderList()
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


function DeleteBill(e, purchaseOrderID, vendorName, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + vendorName + "</b> ?",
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
            if (purchaseOrderID != null && purchaseOrderID != undefined && purchaseOrderID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Purchaseorder/DeletePurchaseorder?${$.param({ "purchaseOrderID": purchaseOrderID})}`,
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
                                    AssociationID: miscExpenseBillID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'DeletePurchaseorder',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'acc_purchaseorder',
                                    APIName: `${baseURL}/Purchaseorder/DeletePurchaseorder`,
                                    MethodName: 'acc_Delete_acc_purchaseorder',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'DeletePurchaseorder ' + vendorName + ' is Deleted'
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