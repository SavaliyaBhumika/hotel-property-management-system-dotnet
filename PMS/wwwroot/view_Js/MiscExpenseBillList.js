let baseURL = getBaseURL();
let tokenvalue = getToken();

let RowId = 0;
$(document).ready(function () {
    GeneralBillList();
  
});


function redirectToMiscExpenseBillList() {
    window.location.href = "../ExpenseManagement/MiscExpenseBillList";
}

function GeneralBillList() {
    BindSkeleton('line', $("#GeneralBillListTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/HkpWidget/GetMiscExpenseBillList`,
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
                RemoveSkeleton($("#GeneralBillListTable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        if (data.data[key].isDefault != true) {
                            ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openBillingModel(\'' + data.data[key].miscExpenseBillID + '\',\'' + false + '\')"></a>';
                            ActionToAppend += '<a class="btn table-btns table-delete-button" id = "itemObject_' + key + '" data - itemObject=' + JSON.stringify(data.data[key].trim) + '  onclick = "DeleteBill(event,\'' + data.data[key].miscExpenseBillID + '\',\'' + data.data[key].vendorName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')" ></a > ';
                        }
                        dataArray.push({ "vendorName": data.data[key].vendorName, "billAmt": data.data[key].billAmt, "paidAmt": data.data[key].paidAmt, "settleAmt": data.data[key].settleAmt, "Action": ActionToAppend });

                    }

                    $('#GeneralBillListTable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "vendorName" },
                            { "data": "billAmt" },
                            { "data": "paidAmt" },
                            { "data": "settleAmt" },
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
                    $('#GeneralBillListTable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'MiscExpenseBill',
                    OperationType_Term: 'SELECT',
                    EntityName: 'acc_MiscExpenseBill',
                    APIName: `${baseURL}/HkpWidget/GetMiscExpenseBillList`,
                    MethodName: 'acc_GeneralBillList',
                    Narration: 'Get General Bill List'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#GeneralBillListTable").parent());
        }
    });
}

function openBillingModel(miscExpenseBillID, isNew) {
    let data = {
        'companyId': getCompanyID(),
        'propertyid': gePropertyID(),
        'MiscExpenseBillID': miscExpenseBillID,
        // 'updateLog': updateLog,
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: `/housekeeping/ExpenseManagement/MiscExpenseBill`,
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#openMiscExpenseBill').html(data);
            $("#openMiscExpenseBill").modal('show');
            $("#frmGeneralBil").removeData('validator');
            $("#frmGeneralBil").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmGeneralBil");
            fnddlPaymentMOPChange();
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
            RowId = $("#accbillTable tbody").find('tr').length;
            
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeMiscExpenseBillModal() {
    $('#openMiscExpenseBill').html('');
    $("#openMiscExpenseBill").modal('hide');
}


function addNewRecord() {
    if ($("#Gross").val() == '' || $("#taxes").val() == '') {
        notify("error", "Error", "Please Fill Value");
        return false;
    }
    if ($("#Gross").val() <= 0) {
        notify("error", "Error", "Gross Value is Greater Than 0");
        $("#Gross").focus();
        return false;
    }
    let sum = (parseFloat($("#Gross").val()) + parseFloat($("#taxes").val()) + parseFloat($("#rate").val())) * parseInt($("#qty").val());
    let ActionToAppend = '';
    ActionToAppend += '<a id="delete" class="btn table-btns table-delete-button" onclick ="deleteRaw(\'' + RowId + '\')"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/

    let newRaw = '';
    newRaw += '<tr id="RowId_' + RowId + '">';
    newRaw += '<td id = "Description_' + RowId + '" > ' + $("#Description").val() + '</td >';
    newRaw += '<td id = "qty_' + RowId + '" > ' + $("#qty").val() + '</td >';
    newRaw += '<td id = "rate_' + RowId + '" > ' + $("#rate").val() + '</td >';
    newRaw += '<td id="Gross_' + RowId + '"> ' + parseFloat($("#Gross").val()) + '</td>';
    newRaw += '<td id="taxes_' + RowId + '">' + parseFloat($("#taxes").val()) + '</td>';
    newRaw += '<td id="total_' + RowId + '" data-total-amt="' + sum + '">' + sum + '</td>';
    newRaw += '<td>' + ActionToAppend + '</td></tr > ';
    $("#accbillTable").append(newRaw);
    RowId = RowId + 1;

    var alltotal = parseFloat($("#total").text());
    //$('#accbillTable tr td[data-total-amt]').each(function () {
        alltotal = alltotal + parseFloat(sum);
    //});
    $("#total").text(alltotal);
    $("#misGeneralBil_PaidAmt").val(parseFloat(alltotal).toFixed(2));
    $("#totalPayment").text(parseFloat(alltotal).toFixed(2));


    $("#ddlAcclist").val('');
    $("#Description").val('');
    $("#Gross").val(1);
    $("#taxes").val('');
}

function deleteRaw(rowno) {
    let totalvalue = $("#total_" + rowno).text();
    var existingvalue = $("#total").text();
    $("#total").text(parseFloat(existingvalue) - parseFloat(totalvalue));
    $("#RowId_" + rowno).remove();

}

function changevalues() {
    var totalno = $("#misGeneralBil_PaidAmt").val();
    $("#totalPayment").text(totalno);
}

function SubmitForm() {

    let itemList = [];
    let dataArray = $("#accbillTable tbody").find('tr');
    let lenth = parseInt(dataArray.length);
    var formDataObject = new FormData();
    for (var i = 0; i <= lenth; i++) {
        if ($("#Description_" + i).text() != '' && $("#Description_" + i).text() != undefined) {

            let Description = $("#Description_" + i).text();
            let Qty = $("#qty_" + i).text();
            let Rate = $("#rate_" + i).text();
            let Gross = $("#Gross_" + i).text();
            let taxes = $("#taxes_" + i).text();
            let total = $("#total_" + i).text();
            let addWarehouse = { "Description": Description, "Qty": Qty, "Rate": Rate, "Gross": Gross, "taxes": taxes, "total": total };
            itemList.push(addWarehouse);
        }
    }
    var TransactionZone = "";
    let url = window.location.href;    if (url.includes("housekeeping")) {        $('#location').text('Housekeeping');        TransactionZone = "Housekeeping"    }    else if (url.includes("frontdesk")) {        $('#location').text('FrontDesk');        TransactionZone = "FrontDesk"    }    else if (url.includes("backoffice")) {        $('#location').text('Backoffice');        TransactionZone = "Backoffice"    }    else {        $('#location').text('Property');    }
  
    for (var j = 0; j < itemList.length; j++) {
        formDataObject.append('GeneraExpensebillDetail[' + j + '].ItemNarration', itemList[j].Description);
        formDataObject.append('GeneraExpensebillDetail[' + j + '].Qty', itemList[j].Qty);
        formDataObject.append('GeneraExpensebillDetail[' + j + '].Rate', itemList[j].Rate);
        formDataObject.append('GeneraExpensebillDetail[' + j + '].GrossAmt', itemList[j].Gross);
        formDataObject.append('GeneraExpensebillDetail[' + j + '].TAX', itemList[j].taxes);
        formDataObject.append('GeneraExpensebillDetail[' + j + '].NetAmt', itemList[j].total);
    }
    formDataObject.append('expensebillpaymen.IsPaymentTrue', $("#IsPaymentTrue").prop('checked'));
    formDataObject.append('expensebillpaymen.SettleAmt', $("#misGeneralBil_PaidAmt").val());
    formDataObject.append('expensebillpaymen.MOP_Term', $("#expensebillpaymen_MOP_Term").val());
    formDataObject.append('expensebillpaymen.PaymentAcctID', $("#ddlPaymentPaymentAcct").val());
    formDataObject.append('expensebillpaymen.CounterID', getCounterID());
    formDataObject.append('expensebillpaymen.TransactionZone_Term', TransactionZone);


    formDataObject.append('misGeneralBil.MiscExpenseBillID', $("#misGeneralBil_MiscExpenseBillID").val());
    formDataObject.append('misGeneralBil.VendorID', $("#termName").val());
    formDataObject.append('misGeneralBil.VendorName', $("#misGeneralBil_VendorName").val());
    formDataObject.append('misGeneralBil.DateOfBill', $("#misGeneralBil_DateOfBill").val());
    formDataObject.append('misGeneralBil.DueDate', $("#misGeneralBil_DueDate").val());
    formDataObject.append('misGeneralBil.ReferenceNo', $("#misGeneralBil_ReferenceNo").val());
    formDataObject.append('misGeneralBil.BillNots', $("#misGeneralBil_BillNots").val());
    formDataObject.append('misGeneralBil.BillAmt', (!isNaN(parseFloat($("#total").text())) ? parseFloat($("#total").text()) : 0));

    formDataObject.append('misGeneralBil.PaidAmt', $("#misGeneralBil_PaidAmt").val());
    formDataObject.append('misGeneralBil.UpdateLog', $("#misGeneralBil_UpdateLog").val());

     debugger;
    if ($("#misGeneralBil_PaidAmt").val() !== "0" && $("#misGeneralBil_PaidAmt").val() !== null)
    {
        if ($("#misGeneralBil_PaidAmt").val() <= parseFloat($("#total").text()))
        {
            ////var dueamt = $("#expensebillpaymen_SettleAmt").val() +
            //if ($("#misGeneralBil_PaidAmt").val() + $("#expensebillpaymen_SettleAmt").val() <= parseFloat($("#total").text()))
            //{


                if ($("#frmGeneralBil").valid()) {
                    if ($("#misGeneralBil_MiscExpenseBillID").val() == null || $("#misGeneralBil_MiscExpenseBillID").val() == '') {
                        $.ajax({
                            type: "POST",
                            url: `${baseURL}/HkpWidget/InsertGeneralBill`,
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
                                        OperationType_Term: 'INSERT',
                                        EntityName: 'acc_MiscExpenseBill',
                                        APIName: `${baseURL}/HkpWidget/InsertGeneralBill`,
                                        MethodName: 'acc_deposit_Insert',
                                        Narration: 'MiscExpenseBill ' + $("#misGeneralBil_VendorName").val() + ' is Inserted'
                                    }
                                    actionLog(actionData);
                                    $('#openMiscExpenseBill').html('');
                                    $("#openMiscExpenseBill").modal('hide');
                                    notify("success", "Success", res.message);
                                    redirectToMiscExpenseBillList()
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
                                    $('#openMiscExpenseBill').html('');
                                    $("#openMiscExpenseBill").modal('hide');
                                    notify("success", "Success", res.message);
                                    redirectToMiscExpenseBillList()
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

            //}
            //else {
            //    notify("error", "Error", "You can not enter more then actual amount of selected Total");
            //}
        }
        else {
            notify("error", "Error", "You can not enter more then actual amount of selected Total");
        }
    }
    else {
        notify("error", "Error", "Select Amt from above list");
    }
}

function fnddlPaymentMOPChange() {
    $("#ddlPaymentPaymentAcct").empty();
    $("#ddlPaymentPaymentAcct").append("<option value=''>Payment Acct</option>");
    if ($("#ddlPaymentMOP").val() !== "") {
        let input = {
            MOP_Term: $("#expensebillpaymen_MOP_Term").val(),
            CompanyID: ""
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: `${getBaseURL()}/Account/GetListByMOP`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            success: function (data) {
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                else if (data.success) {
                    if (data.data.length > 0) {
                        for (key in data.data) {
                            $("#ddlPaymentPaymentAcct").append("<option value='" + data.data[key].acctID + "'>" + data.data[key].accountName + "</option>");
                        }
                        if ($('#expensebillpaymen_PaymentAcctID').val() != null && $('#expensebillpaymen_PaymentAcctID').val() != '') {
                            $('#ddlPaymentPaymentAcct').val($('#expensebillpaymen_PaymentAcctID').val());
                        }
                    }
                }
            },
            error: function (response) {
                notify("error", "Error", response.message);
            }
        });
    }
}


function isBilpaymentChanged(event) {
    if (event.checked) {
        $("#systemUserInfo").removeClass('hide');
        $("#systemUserInfo").addClass('show');
        $("#misGeneralBil_PaidAmt").rules("add", { required: true, messages: { required: "TotalAmount is Required." } });
        $("#expensebillpaymen_MOP_Term").rules("add", { required: true, messages: { required: "Payment Mod is Required." } });
        $("#ddlPaymentPaymentAcct").rules("add", { required: true, messages: { required: "PaymentAccount Type is Required." } });

    }
    else {
        $("#systemUserInfo").removeClass('show');
        $("#systemUserInfo").addClass('hide');
        delete $("#misGeneralBil_PaidAmt").rules.required;
        delete $("#expensebillpaymen_MOP_Term").rules.required;
        delete $("#ddlPaymentPaymentAcct").rules.required;

        $("#misGeneralBil_PaidAmt").rules("remove", "required");
        $("#expensebillpaymen_MOP_Term").rules("remove", "required");
        $("#ddlPaymentPaymentAcct").rules("remove", "required");
       
        $("#misGeneralBil_PaidAmt").val(0);
        $("#expensebillpaymen_MOP_Term").val("");
        $("#ddlPaymentPaymentAcct").val("");
    }
}


function DeleteBill(e, miscExpenseBillID, vendorName, updateLog, rowID) {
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
            if (miscExpenseBillID != null && miscExpenseBillID != undefined && miscExpenseBillID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/HkpWidget/DeleteGeneralBill?${$.param({ "miscExpenseBillID": miscExpenseBillID, "updateLog": updateLog })}`,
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
                                    AssociationType_Term: 'DeleteGeneralBill',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'acc_account',
                                    APIName: `${baseURL}/HkpWidget/DeleteGeneralBill`,
                                    MethodName: 'acc_Delete_MiscExpenseBill',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'DeleteGeneralBill ' + vendorName + ' is Deleted'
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