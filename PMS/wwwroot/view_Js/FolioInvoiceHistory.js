const baseURL = getBaseURL();
const tokenvalue = getToken();
let pdfinvoiceid = null;

$(document).ready(function () {
    GetFolioDetail();
    hideLoader();
    $("#detail_0").click();
    $("[data-convert-date]").each(function () {        if ($(this).attr("data-convert-date") != "") {            $(this).text($.fn.datepicker.DPGlobal.formatDate(new Date($(this).attr("data-convert-date")), getDateFormat(), "en"))        }    });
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

function loadSummary(invoiceId, rowId) {
    pdfinvoiceid = invoiceId;
    $(" .remove-Active").removeClass("active");
    $("#detail_" + rowId).addClass("active");
    BindSkeleton('line', $("#FolioIInvoiceHistoryTable").parent());
    var input = {
        CompanyID: getCompanyID(),
        InvoiceID: invoiceId
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${baseURL}/Folio/FolioInvoiceDetail`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (res) {
            if (res.statusCode == 401) {
                UnAuthorized();
            }
            else {
                if (res.success) {
                    if (res != null && res.data != null) {
                        let taxtotal = 0;
                        let amttotal = 0;
                        let paymenttotal = 0;
                        let qtytotal = 0;
                        let fullTotal = 0;
                        var ActionToAppend = '<tbody>';
                        for (key in res.data) {
                            var sum = parseFloat(res.data[key].Rate) + parseFloat(res.data[key].Tax);
                            var Total = sum * res.data[key].Qty;
                            ActionToAppend += '<tr>';
                            ActionToAppend += '<td> ' + res.data[key].BookNo + '</td>';
                            ActionToAppend += '<td> ' + $.fn.datepicker.DPGlobal.formatDate(new Date(res.data[key].EntryDate), getDateFormat(), "en") + '</td>';
                            ActionToAppend += '<td> ' + res.data[key].Narration + '</td>';
                            ActionToAppend += '<td class="text-align-right"><lable class="mr-2">' + (res.data[key].Credit == 0 ? parseFloat(res.data[key].Rate).toFixed(2):'0.00') + '</lable></td > ';
                            ActionToAppend += '<td class="text-align-right"><lable class="mr-2">' + parseFloat(res.data[key].Tax).toFixed(2) + '</lable></td> ';
                            ActionToAppend += '<td class="text-align-right"><lable class="mr-2">' + res.data[key].Qty + '</lable></td> ';
                            ActionToAppend += '<td class="text-align-right"><lable class="mr-2">' + (res.data[key].Credit == 0 ? parseFloat(Total).toFixed(2) : '0.00') + '</lable></td> ';
                            ActionToAppend += '<td class="text-align-right"><lable class="mr-2">' + (res.data[key].Credit == null? '0.00' :parseFloat(res.data[key].Credit).toFixed(2)) + '</lable></td > ';
                            taxtotal = parseFloat(taxtotal) + parseFloat(res.data[key].Tax);
                            amttotal = parseFloat(amttotal) + (res.data[key].Credit == 0 ? parseFloat(res.data[key].Rate) : 0.00);
                            qtytotal = parseFloat(qtytotal) + parseFloat(res.data[key].Qty);
                            fullTotal = parseFloat(fullTotal) + (res.data[key].Credit == 0 ? parseFloat(Total) : 0.00);
                            paymenttotal = parseFloat(paymenttotal) + parseFloat(res.data[key].Credit == null ? 0 : res.data[key].Credit);

                        }
                        ActionToAppend += '</tbody>';
                        ActionToAppend += '<tfoot><tr>';
                        ActionToAppend += '<th colspan = "3">Total</th>'
                        ActionToAppend += '<th class="text-align-right"><lable class="mr-2">' + amttotal.toFixed(2) + '</lable></th>'
                        ActionToAppend += '<th class="text-align-right"><lable class="mr-2">' + taxtotal.toFixed(2) + '</lable></th>'
                        ActionToAppend += '<th class="text-align-right"><lable class="mr-2">' + qtytotal + '</lable></th>'
                        ActionToAppend += '<th class="text-align-right"><lable class="mr-2">' + fullTotal.toFixed(2) + '</lable></th>'
                        ActionToAppend += '<th colspan="2" class="text-align-right"><lable class="mr-2">' + paymenttotal.toFixed(2) + '</lable></th>'
                        $("#FolioIInvoiceHistoryTable tbody").empty();
                        $("#FolioIInvoiceHistoryTable tfoot").empty();
                        $("#FolioIInvoiceHistoryTable").append(ActionToAppend);
                        RemoveSkeleton($("#FolioIInvoiceHistoryTable").parent());
                    }
                    else {
                        RemoveSkeleton($("#FolioIInvoiceHistoryTable").parent());
                        notify("error", "Error", res.message);
                    }

                }
                else {
                    //hideLoader();
                    RemoveSkeleton($("#CounterHistoryTable").parent());
                    notify("error", "Error", res.message);
                }
            }

        },
        error: function (err) {
            //hideLoader();
            RemoveSkeleton($("#FolioIInvoiceHistoryTable").parent());
            notify("error", "Error", err.responseText);
        }
    });
}

//For Back To View Folio
function ViewFolioPage(folioId, reservationId, folioName, memberId, roomId) {
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/ViewFolio?${$.param({ "data": tokenvalue, "folioId": folioId, "reservationId": reservationId, "folioName": folioName, "memberId": memberId, "roomId": roomId })}`;

    window.location.href = url;

}

function openInvoiceHistory()
{
    var input = {
        CompanyID: getCompanyID(),
        PropertyID: gePropertyID(),
        InvoiceID: pdfinvoiceid
    }
    showSwitchDashboardSpinner(".history-button");
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${baseURL}/Folio/GetInvoiceByID`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (res) {
            if (res.statusCode == 401) {
                UnAuthorized();
            }
            else {
                if (res.success) {
                    var byteCharacters = atob(res.data.invoicePDF);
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
                   
                    window.location.reload();
                }
                else {
                    notify("error", "Error", res.message);
                }
            }
        },
        error: function (err) {
            notify("error", "Error", err.responseText);
        }
    });
}