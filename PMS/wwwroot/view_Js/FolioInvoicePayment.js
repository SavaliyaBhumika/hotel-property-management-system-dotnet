const baseURL = getBaseURL();
const tokenvalue = getToken();

$(document).ready(function () {
    GetFolioDetail();
    hideLoader();
    $("[data-convert-date]").each(function () {
        if ($(this).attr("data-convert-date") != "") {
            $(this).text($.fn.datepicker.DPGlobal.formatDate(new Date($(this).attr("data-convert-date")), getDateFormat(), "en"))
        }
    });
});

function GetFolioDetail() {
    BindSkeleton('line', $("#viewFolioListTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ReservationID: $('#ReservationId').val(),
        FolioID: $('#FolioId').val(),
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Folio/GetFolioDetail`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                if (data != null && data.data != null) {
                    var a = new Date(data.data[0]['ActualCheckInDate']);//moment(), 'M/D/YYYY');
                    var b = new Date(data.data[0]['checkOutDate']);//moment(, 'M/D/YYYY');
                    var nDays = (Date.UTC(new Date(data.data[0]['CheckOutDate']).getFullYear(), new Date(data.data[0]['CheckOutDate']).getMonth(), new Date(data.data[0]['CheckOutDate']).getDate()) -
                        Date.UTC(new Date(data.data[0]['ActualCheckInDate']).getFullYear(), new Date(data.data[0]['ActualCheckInDate']).getMonth(), new Date(data.data[0]['ActualCheckInDate']).getDate())) / 86400000;

                    $('#foliono').text(data.data[0]['FolioNo']);
                    $('#roomno').text(data.data[0]['RoomNo']);
                    $('#arrivalDate').text($.fn.datepicker.DPGlobal.formatDate(new Date(data.data[0]['ActualCheckInDate']), getDateFormat(), "en"));
                    $('#depatureDate').text($.fn.datepicker.DPGlobal.formatDate(new Date(data.data[0]['CheckOutDate']), getDateFormat(), "en"));
                    $('#nights').text(nDays);
                    $('#rateCard').text(data.data[0]['RateName']);
                    $('#balance').text(data.data[0]['Balance']);
                    $('#CheckInDate').val(data.data[0]['ActualCheckInDate']);
                    $('#reservationStatus').val(data.data[0]['Status_Term']);
                    firstDate = data.data[0]['ActualCheckInDate'];
                    lastDate = data.data[0]['CheckOutDate'];
                }
                else {
                    notify("error", "Error", data.message);
                }
            }
            else {
                //hideLoader();
                notify("error", "Error", data.message);
            }


        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

function fnddlPaymentMOPChange() {
    $("#ddlPaymentPaymentAcct").empty();
    $("#ddlPaymentPaymentAcct").append("<option value=''>Payment Acct</option>");
    if ($("#ddlPaymentMOP").val() !== "") {
        let input = {
            MOP_Term: $("#ddlPaymentMOP").val(),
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
                    }
                }
            },
            error: function (response) {
                notify("error", "Error", response.message);
            }
        });
    }
}

function selectAllBill() {
    let dataArray = $("#unbilledList tbody").find('tr');
    let lenth = parseInt(dataArray.length);
    let payAmt = parseFloat( $('#txtPaymentAmount').val() == '' ? 0 : $('#txtPaymentAmount').val());
    if ($('#checkAll').is(":checked")) {
        for (var i = 0; i < lenth; i++) {
            let dueAmt = $("#detail_" + i).data("dueamt");
            if (!$('#detail_' + i).prop('checked') && dueAmt != undefined) {
                $('#detail_' + i).prop('checked', true);
                payAmt = parseFloat(payAmt) + dueAmt;
            }
        }
    }
    else {
        for (var i = 0; i < lenth; i++) {
            $('#detail_' + i).prop('checked', false);
            let dueAmt = $("#detail_" + i).data("dueamt");
            if (dueAmt != undefined) {
                payAmt = parseFloat(payAmt) - dueAmt;
            }
        }
    }
    $('#txtPaymentAmount').val(parseFloat(payAmt).toFixed(2));
}

function fnCalculateAmt(dueAmt, rowNo) {
    let payAmt = parseFloat($('#txtPaymentAmount').val() == '' ? 0 : $('#txtPaymentAmount').val());
    if ($('#detail_' + rowNo).prop('checked')) {
        payAmt = payAmt + parseFloat(dueAmt);
    }
    else {
        payAmt = payAmt - parseFloat(dueAmt);
    }
    $('#txtPaymentAmount').val(parseFloat(payAmt).toFixed(2));
}

function ViewFolioPage(folioId, reservationId, folioName, memberId, roomId) {
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/ViewFolio?${$.param({ "data": tokenvalue, "folioId": folioId, "reservationId": reservationId, "folioName": folioName, "memberId": memberId, "roomId": roomId })}`;

    window.location.href = url;

}

function fnSavePaymentFunction(ReservationID, FolioID, MemberID) {
    if ($("#frmPayment").valid()) {
        if (parseFloat($("#txtPaymentAmount").val()) <= 0) {
            notify("error", "Error", "Amount Should Not be zero or less then zero.");
            return false;
        }
        let payment = {
            ReservationID: ReservationID,
            PaymentAcctID: $("#ddlPaymentPaymentAcct").val(),
            MOP_Term: $("#ddlPaymentMOP").val(),
            FolioID: FolioID,
            MemberID: MemberID,
            CounterID: getCounterID(),
            Amt: parseFloat($("#txtPaymentAmount").val())
        };
        let dataArray = $("#unbilledList tbody").find('tr');
        let lenth = parseInt(dataArray.length);
        let itemList = [];
        let payAmt = parseFloat($('#txtPaymentAmount').val() == '' ? 0 : $('#txtPaymentAmount').val());
        for (var i = 0; i < lenth; i++) {
            if ($('#detail_' + i).prop('checked')) {
                let item = $("#detail_" + i).data("itemobject");
                let settleAmt = payAmt - parseFloat(item.DueAmt);
                let addWarehouse = {};
                if (settleAmt <= 0) {
                    addWarehouse = {
                        "InvoiceID": item.InvoiceID, "ReservationID": ReservationID, "FolioID": FolioID,
                        "ReceiptNo": item.InvoiceNo, "EntryDate": new Date(), "SettleAmt": payAmt.toFixed(2), "NoOfDays": parseInt($('#nights').text())
                    };
                }
                else {
                    addWarehouse = {
                        "InvoiceID": item.InvoiceID, "ReservationID": ReservationID, "FolioID": FolioID,
                        "ReceiptNo": item.InvoiceNo, "EntryDate": new Date(), "SettleAmt": item.DueAmt, "NoOfDays": parseInt($('#nights').text())
                    };
                }
                itemList.push(addWarehouse);
                payAmt = payAmt - parseFloat(item.DueAmt);

            }
        }
        if (itemList.length <= 0) {
            notify("error", "Error", "Please Select Invoice for Payment");
            return false;
        }

        let data = {
            paymentModel: payment,
            folioInvoicePayment: itemList
        }
        showSwitchDashboardSpinner("#btn_res_payment_save");
        $.ajax({
            type: "POST",
            data: JSON.stringify(data),
            url: `${getBaseURL()}/Folio/FolioInvoicePaymentReceived`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            success: function (res) {
                if (res.statusCode === 401) {
                    UnAuthorized();
                }
                else if (res.success) {
                    notify("success", "Success", res.message);

                    var byteCharacters = atob(res.data);
                    var byteNumbers = new Array(byteCharacters.length);
                    for (var i = 0; i < byteCharacters.length; i++) {
                        byteNumbers[i] = byteCharacters.charCodeAt(i);
                    }
                    var byteArray = new Uint8Array(byteNumbers);
                    var blob = new Blob([byteArray], {
                        type: 'application/pdf'
                    });
                    var url = window.URL.createObjectURL(blob);
                    const downloadLink = document.createElement("a");
                    downloadLink.href = url;
                    downloadLink.target = "_blank";
                    downloadLink.click();

                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: FolioID,
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Folio Invoice Payment',
                        OperationType_Term: "PAYMENT RECEIVED",
                        EntityName: 'acc_invoicepayment',
                        APIName: `${getBaseURL()}/Folio/FolioInvoicePaymentReceived`,
                        MethodName: 'acc_invoicepayment_Insert',
                        NewJSON: JSON.stringify(data),
                        Narration: 'Folio No ' + $('#foliono').text() + ' Invoice Payment Received'
                    }
                    actionLog(actionData);
                    window.location.reload();
                }

            },
            error: function (response) {
                notify("error", "Error", response.message);
                hideSpinner("#btn_res_payment_save");
            }
        });
    }
}
