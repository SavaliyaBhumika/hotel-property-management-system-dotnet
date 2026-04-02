const baseURL = getBaseURL();
const tokenvalue = getToken();

var url = new URL(document.URL);
let dataObject = [];
let invoiceDetailObject = [];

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
                    $('#mobileno').val(data.data[0]['MobileNo']);
                    $('#email').val(data.data[0]['EMail']);
                    //$('#arrivalDate').text(moment(data.data[0]['ActualCheckInDate']).format("DD/MM/YYYY"));
                    //$('#depatureDate').text(moment(data.data[0]['CheckOutDate']).format("DD/MM/YYYY"));
                    $('#arrivalDate').text($.fn.datepicker.DPGlobal.formatDate(new Date(data.data[0]['ActualCheckInDate']), getDateFormat(), "en"));
                    $('#depatureDate').text($.fn.datepicker.DPGlobal.formatDate(new Date(data.data[0]['CheckOutDate']), getDateFormat(), "en"));
                    $('#nights').text(nDays);
                    $('#rateCard').text(data.data[0]['RateName']);
                    $('#balance').text(data.data[0]['Balance']);
                    $('#balanceFolio').val(data.data[0]['Balance']);
                    $('#CheckInDate').val(data.data[0]['ActualCheckInDate']);
                    $('#reservationStatus').val(data.data[0]['Status_Term']);
                    firstDate = data.data[0]['ActualCheckInDate'];
                    lastDate = data.data[0]['CheckOutDate'];
                    if (data.data[0]['Status_Term'] == 'CheckOut' || data.data[0]['Status_Term'] == 'Ideal') {
                        $('.hide-button-checkout').addClass('div-hide');
                    }
                    else {
                        $('.show-button-checkout').addClass('div-hide');
                    }
                    GetTransactionList(data.data[0]['ReservationDate'], data.data[0]['CheckOutDate']);

                }
                else {
                    $('#viewFolioListTable').hide();
                    $('#norecoadpage').removeClass('hide');
                    notify("error", "Error", data.message);
                }
            }
            else {
                //hideLoader();
                RemoveSkeleton($("#viewFolioListTable").parent());
                notify("error", "Error", data.message);
                $('#viewFolioListTable').hide();
                $('#norecoadpage').removeClass('hide');
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#viewFolioListTable").parent());
            $('#viewFolioListTable').hide();
            $('#norecoadpage').removeClass('hide');
        }
    });
}

function GetSearchRecord() {

    GetTransactionList(firstDate, lastDate);

}

function GetTransactionList(startDate, endDate) {

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        //CounterID: getCounterID(),
        ReservationID: $('#ReservationId').val(),
        FolioID: $('#FolioId').val(),
        StartDate: new Date(startDate).toISOString(),
        EndDate: new Date(endDate).toISOString()
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Folio/GetAllTransactionForFolio`,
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
                $('#viewFolioListTable').DataTable().clear().destroy();
                $('#viewAccomodationTable').DataTable().clear().destroy();
                $('#viewFoodChargeTable').DataTable().clear().destroy();
                $('#viewMISCTable').DataTable().clear().destroy();
                $('#viewPaymentTable').DataTable().clear().destroy();
                $('#viewDepositTable').DataTable().clear().destroy();
                $('#viewFolioListTable').show();
                $('#norecoadpage').addClass('hide');
                $('#viewAccomodationTable').show();
                $('#norecoadaccomodation').addClass('hide');
                $('#viewFoodChargeTable').show();
                $('#norecoadfood').addClass('hide');
                $('#viewMISCTable').show();
                $('#norecoadmisc').addClass('hide');
                $('#viewPaymentTable').show();
                $('#norecoadpayment').addClass('hide');
                $('#viewDepositTable').show();
                $('#norecoaddeposit').addClass('hide');

                RemoveSkeleton($("#viewFolioListTable").parent());
                if (data != null && data.data != null) {
                    var dataArray = [];
                    var totalCharge = 0;
                    var totalDeposit = 0;
                    var totalPayment = 0;
                    var total = 0;
                    dataObject = data.data;
                    debugger
                    for (key in data.data) {
                        var Action = '';
                        if (data.data[key].status_Term != 'Deposit') {
                            totalCharge = parseFloat(totalCharge) + parseFloat(data.data[key].charge);
                        }
                        if (data.data[key].transactionType_Term == 'Deposit Received') {
                            totalDeposit = parseFloat(totalDeposit) + parseFloat(data.data[key].payment);
                        }
                        else if (data.data[key].transactionType_Term == 'Deposit Refund') {
                            totalDeposit = parseFloat(totalDeposit) - parseFloat(data.data[key].charge);
                        }
                        else if (data.data[key].transactionType_Term == 'Deposit Transferred') {
                            totalDeposit = parseFloat(totalDeposit) - parseFloat(data.data[key].payment);
                        }
                        var date = "";
                        var datetopass = "";
                        if (data.data[key].entryDate != null)
                            datetopass = $.fn.datepicker.DPGlobal.formatDate(new Date(data.data[key].entryDate), getDateFormat(), "en");
                        date = datetopass
                        if (data.data[key].status_Term == 'Payment Received' || data.data[key].status_Term == 'Deposit' || data.data[key].status_Term == 'Discount' || data.data[key].status_Term == 'Balance Adjustment') {
                            if (data.data[key].transactionType_Term != 'Deposit Refund' && data.data[key].transactionType_Term != 'Deposit Received') {
                                totalPayment = parseFloat(totalPayment) + parseFloat(data.data[key].payment);
                            }
                        }
                        if (!data.data[key].isInvoice) {
                            if ($('#reservationStatus').val() == 'CheckOut' || $('#reservationStatus').val() == 'Ideal') {
                                Action += Action;
                            }
                            else {
                                if (data.data[key].payment == 0 && (data.data[key].transactionType_Term != 'Deposit Transferred' && data.data[key].transactionType_Term != 'Deposit Refund')) {
                                    Action += '<div class="dropdown show large-dropdown">';
                                    Action += '<a class="btn action-dropdown-btn p-0" href="#" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                                    Action += '<img src="/media/local-images/icons/option-menu-icon.svg" /> </a>';
                                    Action += '<div class="dropdown-menu action-grid-dropdown" aria-labelledby="dropdownMenuLink">';
                                    Action += '<ul><li><a href="javascript:;" onclick=openTransactionActionModal("Void",\'' + data.data[key].bookID + '\')><img src="/media/local-images/icons/void-icon.svg" />Void</a></li>';
                                    Action += '<li><a href="javascript:;" onclick="openModal(\'' + data.data[key].bookID + '\') "><img src="/media/local-images/icons/details-icon.svg" />Detail</a></li>';
                                    Action += '<li><a href="javascript:;" onclick=openTransactionActionModal("Discount",\'' + data.data[key].bookID + '\')><img src="/media/local-images/icons/discount-icon.svg" />Discount</a></li>';
                                    Action += '<li><a href="javascript:;" onclick=openTransactionActionModal("OverRide",\'' + data.data[key].bookID + '\')><img src="/media/local-images/icons/discount-icon.svg" />OverRide</a></li>';
                                    Action += '</ul></div></div>';
                                }
                                else if (data.data[key].status_Term == 'Deposit' && totalDeposit > 0 && (data.data[key].transactionType_Term != 'Deposit Transferred' && data.data[key].transactionType_Term != 'Deposit Refund')) {
                                    Action += '<div class="dropdown show">';
                                    Action += '<a class="btn action-dropdown-btn p-0" href="#" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                                    Action += '<img src="/media/local-images/icons/option-menu-icon.svg" /> </a>';
                                    Action += '<div class="dropdown-menu action-grid-dropdown" aria-labelledby="dropdownMenuLink">';
                                    Action += '<ul>';
                                    Action += '<li><a href="javascript:;" onclick="openModal(\'' + data.data[key].bookID + '\')"><img src="/media/local-images/icons/details-icon.svg" />Detail</a></li>';
                                    Action += '<li><a href="javascript:;" onclick=openDepositModal("Refund",\'' + data.data[key].bookID + '\')><img src="/media/local-images/icons/void-icon.svg" />Refund</a></li>';
                                    Action += '<li><a href="javascript:;" onclick=openDepositModal("Transfer",\'' + data.data[key].bookID + '\')><img src="/media/local-images/icons/discount-icon.svg" />Transfer</a></li>';
                                    Action += '</ul></div></div>';
                                }
                                else {
                                    Action += '<div class="dropdown show dropdown-less-width">';
                                    Action += '<a class="btn action-dropdown-btn p-0" href="#" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                                    Action += '<img src="/media/local-images/icons/option-menu-icon.svg" /> </a>';
                                    Action += '<div class="dropdown-menu action-grid-dropdown" aria-labelledby="dropdownMenuLink">';
                                    Action += '<ul>';
                                    Action += '<li><a href="javascript:;" onclick="openModal(\'' + data.data[key].bookID + '\')"><img src="/media/local-images/icons/details-icon.svg" />Detail</a></li>';
                                    Action += '</ul></div></div>';
                                }
                            }
                        }
                        else {
                            Action += '<div class="dropdown show dropdown-less-width">';
                            Action += '<a class="btn action-dropdown-btn p-0" href="#" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                            Action += '<img src="/media/local-images/icons/option-menu-icon.svg" /> </a>';
                            Action += '<div class="dropdown-menu action-grid-dropdown" aria-labelledby="dropdownMenuLink">';
                            Action += '<ul>';
                            Action += '<li><a href="javascript:;" onclick="openModal(\'' + data.data[key].bookID + '\')"><img src="/media/local-images/icons/details-icon.svg" />Detail</a></li>';
                            Action += '</ul></div></div>';
                        }
                        

                        dataArray.push({
                            "Transaction": data.data[key].bookNo, "EntryDate": date, "RoomNo": data.data[key].roomNo, "AccountName": data.data[key].accountName, "narration": data.data[key].narration,
                            "Charge": (data.data[key].charge == 0) ? '' : data.data[key].charge
                            //, "NEW": NEW
                            , "Payment": (data.data[key].payment == 0) ? '' : data.data[key].payment, "action": Action, "Status_term": data.data[key].status_Term
                            , "TransactionType_Term": data.data[key].transactionType_Term, "ItemType_Term": data.data[key].itemType_Term, "RefBookID": data.data[key].refBookID
                        });

                    }
                    var record = dataArray.filter(c => c.TransactionType_Term != 'Deposit Refund');
                    var allRecord = record.filter(c => c.TransactionType_Term != 'Deposit Received');
                    total = parseFloat(totalPayment) - parseFloat(totalCharge);
                    //$("#balance").text(total.toFixed(2));
                    //$("#diffTotal").text(total.toFixed(2));
                    $("#totalCharge").text(totalCharge.toFixed(2));
                    $("#totaldeposit").text(totalDeposit.toFixed(2));
                    $("#folioCharge").text(totalCharge.toFixed(2));
                    $("#folioPayment").text(parseFloat(totalPayment).toFixed(2));
                    if (allRecord.length != 0) {
                        $('#viewFolioListTable').DataTable({
                            paging: false,
                            searching: false,
                            ordering: false,
                            info: false,
                            retrieve: true,
                            data: allRecord,
                            columns: [
                                { "data": "Transaction" },
                                { "data": "EntryDate" },
                                { "data": "RoomNo" },
                                { "data": "AccountName" },
                                {
                                    "data": "narration",
                                    "className": "width-60px"
                                },
                                {
                                    "data": "Charge",
                                    "className": "text-align-right",
                                    render: $.fn.dataTable.render.number('', '.', 2, '')
                                },
                                {
                                    "data": "Payment",
                                    "className": "text-align-right",
                                    render: $.fn.dataTable.render.number('', '.', 2, '')
                                },
                                { "data": "action" }
                            ],
                            columnDefs: [
                                { orderable: false, targets: 0 },
                                { orderable: false, targets: -2 },
                                { orderable: false, targets: -1 },
                                { orderable: false, targets: -3 }
                            ],
                        });
                        var accomodation = dataArray.filter(c => c.Status_term == 'Accommodation Charge');
                        viewAccomodationTable(accomodation);
                        var food = dataArray.filter(c => c.ItemType_Term == 'Food');
                        viewFoodChargeTable(food);
                        var misc = dataArray.filter(c => c.Status_term == 'Service Charge');
                        var finalMISC = misc.filter(c => c.ItemType_Term != 'Food');
                        viewMISCTable(finalMISC);
                        var payment = dataArray.filter(c => c.Status_term == 'Payment Received');
                        viewPaymentTable(payment);
                        var deposit = dataArray.filter(c => c.Status_term == 'Deposit');
                        viewDepositTable(deposit);

                    }
                    else {
                        $('#viewFolioListTable').hide();
                        $('#norecoadpage').removeClass('hide');
                        $('#viewAccomodationTable').hide();
                        $('#norecoadaccomodation').removeClass('hide');
                        $('#viewFoodChargeTable').hide();
                        $('#norecoadfood').removeClass('hide');
                        $('#viewMISCTable').hide();
                        $('#norecoadmisc').removeClass('hide');
                        $('#viewPaymentTable').hide();
                        $('#norecoadpayment').removeClass('hide');
                        $('#viewDepositTable').hide();
                        $('#norecoaddeposit').removeClass('hide');
                    }
                }
                else {
                    $('#viewFolioListTable').hide();
                    $('#norecoadpage').removeClass('hide');
                    notify("error", "Error", data.message);
                }
            }
            else {
                //hideLoader();
                RemoveSkeleton($("#viewFolioListTable").parent());
                notify("error", "Error", data.message);
                $('#viewFolioListTable').hide();
                $('#norecoadpage').removeClass('hide');
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#viewFolioListTable").parent());
            $('#viewFolioListTable').hide();
            $('#norecoadpage').removeClass('hide');
        }
    });
}

function viewAccomodationTable(accomodation) {
    if (accomodation.length != 0) {
        $('#viewAccomodationTable').DataTable({
            paging: false,
            searching: false,
            ordering: true,
            info: false,
            retrieve: true,
            data: accomodation,
            columns: [
                { "data": "Transaction" },
                { "data": "EntryDate" },
                { "data": "RoomNo" },
                { "data": "AccountName" },
                {
                    "data": "narration",
                    "className": "width-60px"
                },
                {
                    "data": "Charge",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                {
                    "data": "Payment",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                { "data": "action" }
            ],
            columnDefs: [
                { orderable: false, targets: -2 },
                { orderable: false, targets: -1 },
                { orderable: false, targets: -3 }
            ],

        });

    }
    else {
        $('#viewAccomodationTable').hide();
        $('#norecoadaccomodation').removeClass('hide');
    }

}

function viewFoodChargeTable(foodcharge) {
    if (foodcharge.length != 0) {
        $('#viewFoodChargeTable').DataTable({
            paging: false,
            searching: false,
            ordering: true,
            info: false,
            retrieve: true,
            data: foodcharge,
            columns: [
                { "data": "Transaction" },
                { "data": "EntryDate" },
                { "data": "RoomNo" },
                { "data": "AccountName" },
                {
                    "data": "narration",
                    "className": "width-60px"
                },
                {
                    "data": "Charge",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                {
                    "data": "Payment",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                { "data": "action" }
            ],
            columnDefs: [
                { orderable: false, targets: -2 },
                { orderable: false, targets: -1 },
                { orderable: false, targets: -3 }
            ],

        });
    }
    else {
        $('#viewFoodChargeTable').hide();
        $('#norecoadfood').removeClass('hide');
    }

}

function viewMISCTable(misc) {
    if (misc.length != 0) {
        $('#viewMISCTable').DataTable({
            paging: false,
            searching: false,
            ordering: true,
            info: false,
            retrieve: true,
            data: misc,
            columns: [
                { "data": "Transaction" },
                { "data": "EntryDate" },
                { "data": "RoomNo" },
                { "data": "AccountName" },
                {
                    "data": "narration",
                    "className": "width-60px"
                },
                {
                    "data": "Charge",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                {
                    "data": "Payment",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                { "data": "action" }
            ],
            columnDefs: [
                { orderable: false, targets: -2 },
                { orderable: false, targets: -1 },
                { orderable: false, targets: -3 }
            ],

        });

    }
    else {
        $('#viewMISCTable').hide();
        $('#norecoadmisc').removeClass('hide');
    }

}

function viewPaymentTable(payment) {
    if (payment.length != 0) {
        $('#viewPaymentTable').DataTable({
            paging: false,
            searching: false,
            ordering: true,
            info: false,
            retrieve: true,
            data: payment,
            columns: [
                { "data": "Transaction" },
                { "data": "EntryDate" },
                { "data": "RoomNo" },
                { "data": "AccountName" },
                {
                    "data": "narration",
                    "className": "width-60px"
                },
                {
                    "data": "Charge",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                {
                    "data": "Payment",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                { "data": "action" }
            ],
            columnDefs: [
                { orderable: false, targets: -2 },
                { orderable: false, targets: -1 },
                { orderable: false, targets: -3 }
            ],

        });

    }
    else {
        $('#viewPaymentTable').hide();
        $('#norecoadpayment').removeClass('hide');
    }

}

function viewDepositTable(deposit) {
    if (deposit.length != 0) {
        $('#viewDepositTable').DataTable({
            paging: false,
            searching: false,
            ordering: true,
            info: false,
            retrieve: true,
            data: deposit,
            columns: [
                { "data": "Transaction" },
                { "data": "EntryDate" },
                { "data": "RoomNo" },
                { "data": "AccountName" },
                {
                    "data": "narration",
                    "className": "width-60px"
                },
                {
                    "data": "Charge",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                {
                    "data": "Payment",
                    "className": "text-align-right",
                    render: $.fn.dataTable.render.number('', '.', 2, '')
                },
                { "data": "action" }
            ],
            columnDefs: [
                { orderable: false, targets: -2 },
                { orderable: false, targets: -1 },
                { orderable: false, targets: -3 }
            ],

        });

    }
    else {
        $('#viewDepositTable').hide();
        $('#norecoaddeposit').removeClass('hide');
    }
}

function openModal(bookId) {
    showLoader();

    $.ajax({
        type: "POST",
        url: `/frontdesk/folio/FolioBookDetail?${$.param({ "bookId": bookId })}`,
        //contentType: "application/json;charset=utf-8",
        //datatype: "json",
        success: function (data) {
            $('#folioBookDetail').html(data);
            //$("#folioBookDetail").modal('show');
            $('#folioBookDetail').modal({
                backdrop: 'static',
                keyboard: true,
                show: true
            });
            $('#FolioBookDetail').DataTable({
                paging: false,
                searching: false,
                ordering: false,
                info: false,
                retrieve: true,
            });
            $("[data-convert-date]").each(function () {
                if ($(this).attr("data-convert-date") != "") {
                    $(this).text($.fn.datepicker.DPGlobal.formatDate(new Date($(this).attr("data-convert-date")), getDateFormat(), "en"))
                }
            });
            hideLoader();
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            hideLoader();
        }
    });
}

function closeDetailModal() {
    $('#folioBookDetail').html('');
    $("#folioBookDetail").modal('hide');
}

//For Transaction Menu
function openTransactionActionModal(type, bookId) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    debugger;

    let dataobj = dataObject.filter(c => c.refBookID == bookId && c.adjustmentType_Term == 'DISCOUNT') || [];
    let discountAmt = 0;
    //let discountedAmt = dataobj.forEach(data => discountAmt = discountAmt + data.rate);
    //let 
    dataobj.map(c => c.rate).forEach((ele) => {
        discountAmt += Number(ele);
    });
    debugger;

    var index = dataObject.map(function (element) { return element.bookID; }).indexOf(bookId);
    var inputData = dataObject[index];
    let amt = inputData['rate'] - inputData['tax'];
    inputData['charge'] = amt.toFixed(2);
    let actualAmt = amt - discountAmt;
    inputData['discountAmt'] = discountAmt.toFixed(2);
    inputData['actualAmt'] = actualAmt.toFixed(2);
    $.ajax({
        type: "POST",
        url: `/frontdesk/folio/FolioTransactionAction?${$.param({ "folioDetail": JSON.stringify(inputData), "type": type })}`,
        //contentType: "application/json;charset=utf-8",
        //datatype: "json",
        success: function (data) {
            $('#folioTransactionModel').html(data);
            //$("#folioTransactionModel").modal('show');
            $('#folioTransactionModel').modal({
                backdrop: 'static',
                keyboard: true,
                show: true
            });
            if (type == 'Void') {
                $('#voidDatatable').DataTable({
                    paging: false,
                    searching: false,
                    ordering: false,
                    info: false,
                    retrieve: true,
                    columnDefs: [
                        { targets: [-1], className: "text-align-right" },
                    ],
                });
            }
            else if (type == 'Discount') {
                $('#DiscountDatatable').DataTable({
                    paging: false,
                    searching: false,
                    ordering: false,
                    info: false,
                    retrieve: true,
                    columnDefs: [
                        { targets: [3, -1, -2], className: "text-align-right" },
                    ],
                });
            }
            else if (type == 'OverRide') {
                $('#overRideDatatable').DataTable({
                    paging: false,
                    searching: false,
                    ordering: false,
                    info: false,
                    retrieve: true,
                    columnDefs: [
                        { targets: [-1, -2], className: "text-align-right" },
                    ],
                });
            }
            $("[data-convert-date]").each(function () {
                if ($(this).attr("data-convert-date") != "") {
                    $(this).text($.fn.datepicker.DPGlobal.formatDate(new Date($(this).attr("data-convert-date")), getDateFormat(), "en"))
                }
            });

        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeTransactionActionModal() {
    $('#folioTransactionModel').html('');
    $("#folioTransactionModel").modal('hide');
}

function SaveTransactionAction(type, bookId) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }

    if ($("#reason").val() == '' || $("#reason").val().length < 20) {

        $("#reasonValidation").removeClass('hide');
        return false;
    }
    else {
        $("#reasonValidation").addClass('hide');
    }
    let data = '';
    let url = '';
    let actionLogData = '';
    if (type == 'Void') {
        //data = {
        //    BookId: bookId,
        //    VoidReason: $("#reason").val(),
        //    VoidByUserID: getUserID(),
        //    VoidByCounterID: getCounterID(),
        //}
        data = {
            BkpID: bookId,
            VoidReason: $("#reason").val(),
            UserID: getUserID(),
            CounterID: getCounterID(),
        }
        url = `${baseURL}/ReservationTransaction/TransactionVoid`;
        actionLogData = {
            CompanyID: getEncryptedCompanyID(),
            PropertyID: gePropertyID(),
            AssociationID: bookId,
            UserID: getUserID(),
            PageURL: window.location.href,
            AssociationType_Term: 'VOID',
            OperationType_Term: 'UPDATE',
            EntityName: 'acct_AllTransactionVoid',
            APIName: `${baseURL}/ReservationTransaction/AllTransactionVoid`,
            MethodName: 'acct_AllTransactionVoid',
            NewJSON: JSON.stringify(data),
            Narration: 'Transaction Void for  ' + $('#folioName').text() + ''
        }
    }
    else if (type == 'Discount') {
        var discountType = $("#discountType").prop('checked');
        let percentage = 0;
        if (discountType) {
            percentage = $("#discamount").val();
        }
        else {
            let discountAmount = parseFloat($("#discamount").val()) || 0;
            let Amount = parseInt($("#discount").text());
            percentage = (discountAmount * 100) / Amount;
        }

        data = {
            CompanyID: getEncryptedCompanyID(),
            PropertyID: gePropertyID(),
            ReservationID: $('#ReservationId').val(),
            BkpID: bookId,
            DiscountNarration: $("#reason").val(),
            DiscountByUserID: getUserID(),
            DiscountCounterID: getCounterID(),
            DiscountPercentage: (parseFloat(percentage) != NaN) ? parseFloat(percentage).toFixed(2) : parseFloat(0).toFixed(2)
        }
        url = `${baseURL}/ReservationTransaction/PostTransactionDiscount`;
        actionLogData = {
            CompanyID: getEncryptedCompanyID(),
            PropertyID: gePropertyID(),
            AssociationID: bookId,
            UserID: getUserID(),
            PageURL: window.location.href,
            AssociationType_Term: 'DISCOUNT',
            OperationType_Term: 'UPDATE',
            EntityName: 'acct_PostTransactionDiscount',
            APIName: `${baseURL}/ReservationTransaction/PostTransactionDiscount`,
            MethodName: 'acct_PostTransactionDiscount',
            NewJSON: JSON.stringify(data),
            Narration: 'Discount for  ' + $('#folioName').text() + ''
        }
    }
    else if (type == 'OverRide') {
        data = {
            BkpID: bookId,
            OverrideAmt: $("#amount").val(),
            OverrideReason: $("#reason").val(),
            OverrideByUserID: getUserID(),
            OverrideByCounterID: getCounterID(),
        }
        url = `${baseURL}/ReservationTransaction/TransactionOverride`;
        actionLogData = {
            CompanyID: getEncryptedCompanyID(),
            PropertyID: gePropertyID(),
            AssociationID: bookId,
            UserID: getUserID(),
            PageURL: window.location.href,
            AssociationType_Term: 'OVERRIDE',
            OperationType_Term: 'UPDATE',
            EntityName: 'acct_TransactionOverride',
            APIName: `${baseURL}/ReservationTransaction/TransactionOverride`,
            MethodName: 'acct_TransactionOverride',
            NewJSON: JSON.stringify(data),
            Narration: 'Override for  ' + $('#folioName').text() + ''
        }
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: url,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        beforeSend: function () {
            showSwitchDashboardSpinner('#btn_transaction_save');
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                hideSpinner('#btn_transaction_save');
                notify("success", "Success", data.message);
                closeTransactionActionModal();
                GetFolioDetail();
                //GetTransactionList(firstDate, lastDate);

                actionLog(actionLogData);
            }
            else {
                notify("error", "Error", data.message);
                hideSpinner('#btn_transaction_save');
            }
        },
        error: function (res) {
            notify("error", "Error", res.message);
            hideSpinner('#btn_transaction_save');
        }
    });
}

function checkAmount() {
    var discountType = $("#discountType").prop('checked');
    if (parseInt($("#discount").text()) < 0) {
        notify("error", "Error", "You Can not Apply Discount Because Already given.");
        $('#btn_transaction_save').attr('disabled', 'disabled');
    }
    else {
        $('#btn_transaction_save').removeAttr('disabled');
        if (discountType) {
            if (parseInt($("#discamount").val()) > 100) {
                $("#discamount").val(100);
            }
            let discountAmount = parseFloat($("#discamount").val()) || 0;
            let Amount = parseFloat($("#discount").text());
            let percentageamount = (discountAmount * Amount) / 100;
            $("#discountAmt").text(percentageamount.toFixed(2));
        }
        else {

            if (parseInt($("#discamount").val()) > parseInt($("#discount").text())) {
                $("#discamount").attr("max", parseInt($("#discount").text()));
                $("#discamount").val(parseInt($("#discount").text()));
            }
            $("#discountAmt").text($("#discamount").val());
        }
    }
}

// For Payment Model

function fnOpenmodalViewFolioPayment() {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    if ($("#ReservationId").val() !== "" && $("#FolioId").val() !== "" && $("#CheckInDate").val() !== "") {
        fnGetReservationCalculateCheckInPayment({
            ReservationID: $("#ReservationId").val(),
            FolioID: $("#FolioId").val(),
            IsForCheckIn: false,
            CheckInDate: $("#CheckInDate").val()
        });
        $("#modalReservationPayment").modal();
    }
}

function fnCallSavePaymentFunctionFromViewFolioPageWithPara() {
    if ($("#ReservationId").val() !== "" && $("#MemberId").val() !== "" && $("#FolioId").val() !== "") {
        fnSavePayment($("#ReservationId").val(), $("#FolioId").val(), $("#MemberId").val(), $("#foliono").text());
        //GetTransactionList(firstDate, lastDate);
        //$('#modalReservationPayment').modal('hide');
    }
}

//For Deposit Refund and Transfer

function openDepositModal(type, bookId) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    var index = dataObject.map(function (element) { return element.bookID; }).indexOf(bookId);
    let totalDeposit = parseFloat($('#totaldeposit').text())
    dataObject[index].totalDeposit = totalDeposit;
    var inputData = dataObject[index];
    $.ajax({
        type: "POST",
        url: `/frontdesk/folio/FolioDepositModelPopup?${$.param({ "token": tokenvalue, "folioDetail": JSON.stringify(inputData), "type": type })}`,
        //contentType: "application/json;charset=utf-8",
        //datatype: "json",
        success: function (data) {
            $('#DepositModel').html(data);
            $("#DepositModel").modal('show');
            if (type == 'Refund') {
                $('#RefundDatatable').DataTable({
                    paging: false,
                    searching: false,
                    ordering: false,
                    info: false,
                    retrieve: true,
                    columnDefs: [
                        { targets: [-1], className: "text-align-right" },
                    ],
                });
            }
            else if (type == 'Transfer') {
                $('#TransferDatatable').DataTable({
                    paging: false,
                    searching: false,
                    ordering: false,
                    info: false,
                    retrieve: true,
                    columnDefs: [
                        { targets: [-1], className: "text-align-right" },
                    ],
                });
            }
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function folioPaymentMOPChange() {
    $("#depositAcct").empty();
    $("#depositAcct").append("<option value=''>Payment Acct</option>");
    if ($("#depositMOP").val() !== "") {
        let input = {
            MOP_Term: $("#depositMOP").val(),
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
                if (data.success) {
                    if (data.data.length > 0) {
                        for (key in data.data) {
                            $("#depositAcct").append("<option value='" + data.data[key].acctID + "'>" + data.data[key].accountName + "</option>");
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

function SaveDepositTransaction(type, bookId) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }

    if ($("#depositMOP").val() == "" && $("#depositAcct").val() == "") {
        notify("error", "Error", "Please Select MOP and Account Type");
        return false;
    }

    let data = '';
    let url = '';
    if (type == 'Refund') {
        if ($("#RefundAmt").val() == 0) {
            notify("error", "Error", "Amount Should not be Zero");
            return false;
        }
        data = {
            DepositBookID: bookId,
            CompanyID: getCompanyID(),
            PropertyID: gePropertyID(),
            ReservationID: $("#ReservationId").val(),
            FolioID: $("#FolioId").val(),
            MemberID: $("#MemberId").val(),
            CounterID: getCounterID(),
            Amt: $("#RefundAmt").val(),
            UserID: getUserID(),
            PaymentAcctID: $("#depositAcct").val(),
            MOP_Term: $("#depositMOP").val(),
        }
        url = `${baseURL}/ReservationTransaction/DepositRefund`;
        actionLogData = {
            CompanyID: getEncryptedCompanyID(),
            PropertyID: gePropertyID(),
            AssociationID: bookId,
            UserID: getUserID(),
            PageURL: window.location.href,
            AssociationType_Term: 'REFUND',
            OperationType_Term: 'UPDATE',
            EntityName: 'acct_DepositRefund',
            APIName: `${baseURL}/ReservationTransaction/DepositRefund`,
            MethodName: 'acct_DepositRefund',
            NewJSON: JSON.stringify(data),
            Narration: 'Refund for  ' + $('#folioName').text() + ''
        }
    }
    else if (type == 'Transfer') {
        if ($("#transferAmt").val() == 0) {
            notify("error", "Error", "Amount Should not be Zero");
            return false;
        }
        data = {
            DepositBookID: bookId,
            CompanyID: getCompanyID(),
            PropertyID: gePropertyID(),
            ReservationID: $("#ReservationId").val(),
            FolioID: $("#FolioId").val(),
            MemberID: $("#MemberId").val(),
            CounterID: getCounterID(),
            Amt: $("#transferAmt").val(),
            UserID: getUserID(),
        }
        url = `${baseURL}/ReservationTransaction/DepositTransferred`;
        actionLogData = {
            CompanyID: getEncryptedCompanyID(),
            PropertyID: gePropertyID(),
            AssociationID: bookId,
            UserID: getUserID(),
            PageURL: window.location.href,
            AssociationType_Term: 'TRANSFER',
            OperationType_Term: 'UPDATE',
            EntityName: 'acct_DepositTransferred',
            APIName: `${baseURL}/ReservationTransaction/DepositTransferred`,
            MethodName: 'acct_DepositTransferred',
            NewJSON: JSON.stringify(data),
            Narration: 'Deposit Transfer for  ' + $('#folioName').text() + ''
        }
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: url,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        beforeSend: function () {
            showSwitchDashboardSpinner('#btn_deposit_refund');
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                hideSpinner('#btn_deposit_refund');
                notify("success", "Success", data.message);
                $('#DepositModel').modal('hide');
                GetFolioDetail();
                //GetTransactionList(firstDate, lastDate);
                actionLog(actionLogData);
            }
            else {
                notify("error", "Error", data.message);
                hideSpinner('#btn_deposit_refund');
            }
        },
        error: function (res) {
            notify("error", "Error", res.message);
            hideSpinner('#btn_deposit_refund');
        }
    });
}

//For Quick Post Model
function QuickPostModal() {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'folioid': $("#FolioId").val(),
        'reservationID': $("#ReservationId").val(),
        'memberId': $("#MemberId").val(),
        'roomNo': $("#roomno").text(),
        'folioNo': $("#foliono").text(),
        'name': $("#folioName").text(),
        'balance': $("#balance").text()
    };
    showLoader();

    $.ajax({
        type: "POST",
        url: '/frontdesk/Quickpost/Quickpost',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        success: function (data) {

            $('#quickPostModel').html(data);
            $('#quickPostModel').modal({ backdrop: 'static', keyboard: true, show: true });
            hideLoader();
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            hideLoader();
        }
    });
}

function closeQuickPostModal() {
    $('#quickPostModel').html('');
    $("#quickPostModel").modal('hide');
}

function redirectToList() {
    closeQuickPostModal();
    GetFolioDetail();
    //GetTransactionList(firstDate, lastDate);
}

//For Print Statement
function printStatement(folioId, reservationId) {
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/PrintFolioStatement?${$.param({ "folioId": folioId, "reservationId": reservationId, "startDate": firstDate, "endDate": lastDate })}`;

    window.open(url, '_blank');
}

//For Post Accomodation Charge
function openPostAccomodationModal(folioId, reservationId, roomId) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    $.ajax({
        type: "POST",
        url: `/frontdesk/folio/PostAccommodationCharge?${$.param({ "token": tokenvalue, "folioId": folioId, "reservationId": reservationId, "roomId": roomId, "startDate": firstDate, "endDate": lastDate, "counterId": getCounterID() })}`,
        //contentType: "application/json;charset=utf-8",
        //datatype: "json",
        success: function (data) {
            $('#PostAccomodationModel').html(data);
            //$("#PostAccomodationModel").modal('show');
            $('#PostAccomodationModel').modal({
                backdrop: 'static',
                keyboard: true,
                show: true
            });
            $('#PostAccomodation').DataTable({
                paging: false,
                searching: false,
                ordering: false,
                info: false,
                retrieve: true,
                columnDefs: [
                    { targets: [1, 2], className: "text-align-right" },
                ],
            });
            $("[data-convert-date]").each(function () {
                if ($(this).attr("data-convert-date") != "") {
                    $(this).text($.fn.datepicker.DPGlobal.formatDate(new Date($(this).attr("data-convert-date")), getDateFormat(), "en"))
                }
            });

        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closePostAccomodationModal() {
    $('#PostAccomodationModel').html('');
    $("#PostAccomodationModel").modal('hide');
}

//For Post Service Charge
function openPostServiceModal(folioId, reservationId, roomId) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }

    showLoader();
    $.ajax({
        type: "POST",
        url: `/frontdesk/folio/PostServiceCharge?${$.param({ "token": tokenvalue, "folioId": folioId, "reservationId": reservationId, "roomId": roomId, "startDate": firstDate, "endDate": lastDate, "counterId": getCounterID() })}`,
        //contentType: "application/json;charset=utf-8",
        //datatype: "json",
        success: function (data) {
            $('#PostServiceModel').html(data);
            $('#PostServiceModel').modal({
                backdrop: 'static',
                keyboard: true,
                show: true
            });
            $('#PostService').DataTable({
                paging: false,
                searching: false,
                ordering: false,
                info: false,
                retrieve: true,
                columnDefs: [
                    { targets: [3, 4, 5, 6], className: "text-align-right" },
                ],
            });

            firstServiceDate = firstDate;
            lastServiceDate = lastDate;
            $('#servicedateRangePicker').daterangepicker({
                "showDropdowns": true,
                ranges: {
                    'Today': [moment(), moment()],
                    'Yesterday': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
                    'Last 7 Days': [moment().subtract(6, 'days'), moment()],
                    'Last 30 Days': [moment().subtract(29, 'days'), moment()],
                    'This Month': [moment().startOf('month'), moment().endOf('month')],
                    'Last Month': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')]
                },
                "alwaysShowCalendars": true,
                "startDate": new Date(firstServiceDate),
                "endDate": new Date(lastServiceDate),
                "cancelClass": "btn-secondary"
            }, function (start, end, label) {
                console.log('New date range selected: ' + start.format('YYYY-MM-DD') + ' to ' + end.format('YYYY-MM-DD') + ' (predefined range: ' + label + ')');
                firstServiceDate = start.format('YYYY-MM-DD');
                lastServiceDate = end.format('YYYY-MM-DD');
            });
            $('#ItemID').select2();
            $("[data-convert-date]").each(function () {
                if ($(this).attr("data-convert-date") != "") {
                    $(this).text($.fn.datepicker.DPGlobal.formatDate(new Date($(this).attr("data-convert-date")), getDateFormat(), "en"))
                }
            });

            hideLoader();
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            hideLoader();
        }
    });
}

function closePostServiceModal() {
    $('#PostServiceModel').html('');
    $("#PostServiceModel").modal('hide');
}

function postService(reservationId, counterId, resServiceID, serviceDate, rowId) {
    let input = {
        ReservationID: reservationId,
        CounterID: counterId,
        ResServiceID: resServiceID,
        ServiceDate: serviceDate
    }
    let itemList = [];
    itemList.push(input);
    $.ajax({
        type: "POST",
        data: JSON.stringify(itemList),
        url: `${getBaseURL()}/ReservationTransaction/PostServiceCharge`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.success) {
                $('#servicelabel_' + rowId + '').text('Posted');
                $('#servicelabel_' + rowId + '').removeClass('labelColor');
                $('#servicecheck_' + rowId + '').prop('checked', false);
                $('#servicecheck_' + rowId + '').attr("disabled", true);
                notify("success", "Success", data.message);
                GetFolioDetail();
                //GetTransactionList(firstDate, lastDate);
                actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    AssociationID: reservationId,
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'SERVICE CHARGE',
                    OperationType_Term: 'UPDATE',
                    EntityName: 'acct_PostServiceCharge',
                    APIName: `${baseURL}/ReservationTransaction/PostServiceCharge`,
                    MethodName: 'acct_PostServiceCharge',
                    NewJSON: JSON.stringify(itemList),
                    Narration: 'Post Service Charge for  ' + $('#folioName').text() + ''
                }
                actionLog(actionLogData);
            }
            else {
                notify("error", "Error", data.message);
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

function postBulkService() {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }

    showLoader();
    let dataArray = $("#PostService").find('tr');
    let lenth = parseInt(dataArray.length);
    let itemList = [];
    let reservationID = '';
    for (var i = 0; i <= lenth; i++) {
        if ($('#servicecheck_' + i).is(":checked")) {
            let item = $("#servicecheck_" + i).data("serviceobject");
            let ReservationID = item.ReservationID;
            reservationID = item.ReservationID;
            let CounterID = getCounterID();
            let ResServiceID = item.ResServiceID;
            let ServiceDate = item.ServiceDate;
            let addWarehouse = { "ReservationID": ReservationID, "CounterID": CounterID, "ResServiceID": ResServiceID, "ServiceDate": ServiceDate, "key": i };
            itemList.push(addWarehouse);
        }
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(itemList),
        url: `${getBaseURL()}/ReservationTransaction/PostServiceCharge`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        beforeSend: function () {
            showSwitchDashboardSpinner('#btn_post_service_save');
        },
        success: function (data) {
            if (data.success) {
                for (var j = 0; j < itemList.length; j++) {
                    $('#servicelabel_' + itemList[j].key + '').text('Posted');
                    $('#servicelabel_' + itemList[j].key + '').removeClass('labelColor');
                    $('#servicecheck_' + itemList[j].key + '').prop('checked', false);
                    $('#servicecheck_' + itemList[j].key + '').attr("disabled", true);
                }
                hideSpinner('#btn_post_service_save');
                hideLoader();
                notify("success", "Success", data.message);
                GetFolioDetail();
                //GetTransactionList(firstDate, lastDate);
                actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    AssociationID: reservationID,
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'SERVICE CHARGE',
                    OperationType_Term: 'BULK UPDATE',
                    EntityName: 'acct_PostServiceCharge',
                    APIName: `${baseURL}/ReservationTransaction/PostServiceCharge`,
                    MethodName: 'acct_PostServiceCharge',
                    NewJSON: JSON.stringify(itemList),
                    Narration: 'Post Bulk Service Charge for  ' + $('#folioName').text() + ''
                }
                actionLog(actionLogData);
            }
            else {
                notify("error", "Error", data.message);
                hideLoader();
                hideSpinner('#btn_post_service_save');
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
            hideSpinner('#btn_post_service_save');
        }
    });
}

function selectAllPost() {
    let dataArray = $("#PostService").find('tr');
    let lenth = parseInt(dataArray.length);
    if ($('#selectAll').is(":checked")) {
        for (var i = 0; i <= lenth; i++) {
            if (!$('#servicecheck_' + i).is(":disabled")) {
                $('#servicecheck_' + i).prop('checked', true);
            }
        }
    }
    else {
        for (var i = 0; i <= lenth; i++) {
            $('#servicecheck_' + i).prop('checked', false);
        }
    }
}

function GetSearchServiceCharge(folioId, reservationId, roomId) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }

    BindSkeleton('line', $("#PostService").parent());
    let input = {
        FolioID: folioId,
        ReservationID: reservationId,
        CheckInDate: firstServiceDate,
        CheckOutDate: lastServiceDate,
        RoomID: roomId,
        ItemID: ($('#ItemID').val() == '') ? null : $('#ItemID').val(),
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${getBaseURL()}/Widget/GetUnPostedserviceChargesList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {

            if (data.success) {
                $('#PostService').DataTable().clear().destroy();
                RemoveSkeleton($("#PostService").parent());
                if (data != null && data.data != null) {
                    //notify("success", "Success", data.message);
                    var dataArray = [];
                    for (key in data.data) {
                        var Action = '';
                        var checkboxAction = '';
                        var counterID = getCounterID();
                        var date = "";
                        var datetopass = "";
                        if (data.data[key].ServiceDate != null)
                            datetopass = moment(data.data[key].ServiceDate).format("DD/MM/YYYY");
                        date = datetopass

                        Action += '<span class="labelColor" id="servicelabel_' + key + '"><a class="cursor-pointer" onclick="postService(\'' + data.data[key].ReservationID + '\',\'' + counterID + '\',\'' + data.data[key].ResServiceID + '\',\'' + data.data[key].ServiceDate + '\',\'' + key + '\')">Post</a></span>';
                        checkboxAction += '<input id="servicecheck_' + key + '" type="checkbox" data-serviceobject=\'' + JSON.stringify(data.data[key]) + '\'> ' + date + '';

                        dataArray.push({
                            "ServiceDate": checkboxAction, "ItemName": data.data[key].ItemName, "Qty": data.data[key].Qty,
                            "Amt": data.data[key].Amt, "TAX": data.data[key].TAX
                            //, "NEW": NEW
                            , "Total": data.data[key].Total, "action": Action
                        });
                    }
                    $('#PostService').DataTable({
                        paging: false,
                        searching: false,
                        ordering: false,
                        info: false,
                        retrieve: true,
                        columnDefs: [
                            { targets: [3, 4, 5, 6], className: "text-align-right" },
                        ],
                        data: dataArray,
                        columns: [
                            { "data": "ServiceDate" },
                            { "data": "ItemName" },
                            { "data": "Qty" },
                            {
                                "data": "Amt",
                                "className": "text-align-right",
                                render: $.fn.dataTable.render.number('', '.', 2, '')
                            },
                            {
                                "data": "TAX",
                                "className": "text-align-right",
                                render: $.fn.dataTable.render.number('', '.', 2, '')
                            },
                            {
                                "data": "Total",
                                "className": "text-align-right",
                                render: $.fn.dataTable.render.number('', '.', 2, '')
                            },
                            {
                                "data": "action"
                            }
                        ],
                    });
                }
                else {
                    $('#PostService').hide();
                    $('#norecoadpage').removeClass('hide');
                    notify("error", "Error", data.message);
                }
            }
            else {
                notify("error", "Error", data.message);
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

//For Folio Invoice
function openFolioInvoiceModal() {
    $.ajax({
        type: "POST",
        url: `/frontdesk/folio/FolioInvoice`,
        //contentType: "application/json;charset=utf-8",
        //datatype: "json",
        success: function (data) {
            $('#FolioInvoice').html(data);
            $('#FolioInvoice').modal({
                backdrop: 'static',
                keyboard: true,
                show: true
            });

            BindSkeleton('line', $("#FolioInvoiceTable").parent());
            GetFolioTransactionForInvoice();

        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            hideLoader();
        }
    });
}

function GetFolioTransactionForInvoice() {

    let input = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        //CounterID: getCounterID(),
        ReservationID: $('#ReservationId').val(),
        FolioID: $('#FolioId').val(),
        StartDate: null,
        EndDate: null
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${baseURL}/Folio/GetAllUnbilledTransactionForFolio`,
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
                $('#FolioInvoiceTable').DataTable().clear().destroy();
                $('#FolioInvoiceTable').show();

                RemoveSkeleton($("#FolioInvoiceTable").parent());
                if (data != null && data.data != null && data.data.length != 0) {
                    $('#historynorecoardpage').addClass('div-hide');

                    var dataArray = [];
                    var billAmt = 0;
                    var dueAmt = 0;
                    var recievedAmt = 0;
                    var Tax = 0;
                    var total = 0;
                    invoiceDetailObject = data.data;
                    for (key in data.data) {
                        var Action = '';
                        var date = "";
                        var datetopass = "";
                        if (data.data[key].entryDate != null)
                            datetopass = $.fn.datepicker.DPGlobal.formatDate(new Date(data.data[key].entryDate), getDateFormat(), "en");
                        date = datetopass

                        billAmt = parseFloat(billAmt) + parseFloat(data.data[key].charge);
                        recievedAmt = parseFloat(recievedAmt) + parseFloat(data.data[key].payment);
                        Tax = parseFloat(Tax) + parseFloat(data.data[key].tax);
                        dataArray.push({
                            "Transaction": data.data[key].bookNo, "EntryDate": date, "RoomNo": data.data[key].roomNo, "AccountName": data.data[key].accountName, "narration": data.data[key].narration,
                            "Charge": (data.data[key].charge == 0) ? '' : data.data[key].charge
                            //, "NEW": NEW
                            , "Payment": (data.data[key].payment == 0) ? '' : data.data[key].payment, "Status_term": data.data[key].status_Term
                        });
                    }
                    dueAmt = parseFloat(billAmt) - parseFloat(recievedAmt);

                    $("#billAmt").val(billAmt.toFixed(2));
                    $("#recievedAmt").val(recievedAmt.toFixed(2));
                    $("#dueAmt").val(dueAmt.toFixed(2));
                    $("#Tax").val(Tax.toFixed(2));

                    if (dataArray.length != 0) {
                        $('#FolioInvoiceTable').DataTable({
                            paging: false,
                            searching: false,
                            ordering: false,
                            info: false,
                            retrieve: true,
                            data: dataArray,
                            columns: [
                                { "data": "Transaction" },
                                { "data": "EntryDate" },
                                { "data": "RoomNo" },
                                { "data": "AccountName" },
                                {
                                    "data": "narration",
                                    "className": "width-60px"
                                },
                                {
                                    "data": "Charge",
                                    "className": "text-align-right",
                                    render: $.fn.dataTable.render.number('', '.', 2, '')
                                },
                                {
                                    "data": "Payment",
                                    "className": "text-align-right",
                                    render: $.fn.dataTable.render.number('', '.', 2, '')
                                }
                            ],
                            columnDefs: [
                                { orderable: false, targets: 0 },
                                { orderable: false, targets: -2 },
                                { orderable: false, targets: -1 },
                                { orderable: false, targets: -3 }
                            ],
                        });

                    }
                    else {
                        $('#FolioInvoiceTable').hide();
                        $('#norecoadpage').removeClass('hide');
                    }
                }
                else {
                    $('#FolioInvoiceTable').hide();
                    $('#historynorecoardpage').removeClass('div-hide');
                    notify("error", "Error", data.message);
                }
            }
            else {
                //hideLoader();
                RemoveSkeleton($("#FolioInvoiceTable").parent());
                notify("error", "Error", data.message);
                $('#FolioInvoiceTable').hide();
                $('#historynorecoardpage').removeClass('div-hide');
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#FolioInvoiceTable").parent());
            $('#FolioInvoiceTable').hide();
            $('#norecoadpage').removeClass('hide');
        }
    });
}

function closeFolioInvoiceModal() {
    $('#FolioInvoice').html('');
    $("#FolioInvoice").modal('hide');
}

function SaveInvoice() {
    $("#login_spinner").removeClass('hide');
    document.getElementById("generateInvoice").disabled = true;
    var nDays = (Date.UTC(new Date(invoiceEndDate).getFullYear(), new Date(invoiceEndDate).getMonth(), new Date(invoiceEndDate).getDate()) -
        Date.UTC(new Date(invoiceStartDate).getFullYear(), new Date(invoiceStartDate).getMonth(), new Date(invoiceStartDate).getDate())) / 86400000;
    let duedate = new Date(invoiceStartDate.getFullYear(), invoiceStartDate.getMonth() + 1, 5);
    let url = window.location.pathname.split("/");
    let billingLocation_Term = url[1];

    let invoiceData = $("#FolioInvoiceTable tbody tr");
    let lenth = parseInt(invoiceData.length);
    let itemList = [];
    for (var i = 0; i < lenth; i++) {
        let Status_Term = '';
        if (invoiceDetailObject[i].itemType_Term == '' || invoiceDetailObject[i].itemType_Term == null) {
            if (invoiceDetailObject[i].status_Term == 'Accommodation Charge') {
                Status_Term = 'Rent Charges';
            }
            else if (invoiceDetailObject[i].status_Term == 'Payment Received') {
                Status_Term = 'Amount Received';
            }
            else if (invoiceDetailObject[i].status_Term == 'Deposit') {
                Status_Term = invoiceDetailObject[i].associationType_Term;
            }
            else if (invoiceDetailObject[i].status_Term == 'Discount') {
                Status_Term = 'Discount';
            }
            else {
                Status_Term = invoiceDetailObject[i].status_Term;
            }
        }
        else if (invoiceDetailObject[i].itemType_Term == 'Service' || invoiceDetailObject[i].itemType_Term == 'Laundry' || invoiceDetailObject[i].itemType_Term == 'ROOM SERVICE CHARGE') {
            Status_Term = 'Maintenance Charges';
        }
        else if (invoiceDetailObject[i].itemType_Term == 'Food') {
            Status_Term = 'Food charges';
        }
        else if (invoiceDetailObject[i].itemType_Term == 'RENT COLLECTION') {
            Status_Term = 'Rent Charges';
        }
        else if (invoiceDetailObject[i].itemType_Term == 'RECEIVABLE' || invoiceDetailObject[i].itemType_Term == 'CANCELLATION CHARGE') {
            Status_Term = 'MISC Charges';
        }

        let serviceRate = invoiceDetailObject[i].rate - invoiceDetailObject[i].tax;
        let BookID = invoiceDetailObject[i].bookID;
        let BookNo = invoiceDetailObject[i].bookNo;
        let EntryDate = invoiceDetailObject[i].entryDate;
        let Narration = invoiceDetailObject[i].narration;
        let NoOfDays = nDays;
        let Rate = serviceRate;
        let Qty = invoiceDetailObject[i].qty;
        let Total = $('#billAmt').val();
        let TAX = invoiceDetailObject[i].tax;
        let Payment = invoiceDetailObject[i].payment;
        let AdjustmentType_Term = (invoiceDetailObject[i].adjustmentType_Term == null ? '' : invoiceDetailObject[i].adjustmentType_Term);
        let AdjustmentAmt = 0;//invoiceDetailObject[i].AdjustmentAmt;
        let addItem = {
            "BookID": BookID, "BookNo": BookNo, "EntryDate": EntryDate, "Narration": Narration,
            "Status_Term": Status_Term, "NoOfDays": NoOfDays, "Rate": Rate, "Qty": Qty,
            "Total": Total, "TAX": TAX, "Payment": Payment, "AdjustmentType_Term": AdjustmentType_Term, "AdjustmentAmt": AdjustmentAmt
        };
        itemList.push(addItem);
    }
    let balancePaid = $('#balanceFolio').val();
    let balanceAmt = (balancePaid > 0 ? balancePaid : 0.00);
    let input = {
        MemberID: $('#MemberId').val(),
        BillTo_Term: 'Member',
        BillAmt: $('#billAmt').val(),
        ReceivedAmt: $('#recievedAmt').val(),
        DueAmt: $('#dueAmt').val(),
        DueDate: duedate,
        TAX: $('#Tax').val(),
        BillingLocation_Term: billingLocation_Term,
        ReservationID: $('#ReservationId').val(),
        AssociationID: $('#FolioId').val(),
        FolioID: $('#FolioId').val(),
        PeriodStartDate: new Date(invoiceStartDate).toISOString(),
        PeriodEndDate: new Date(invoiceEndDate).toISOString(),
        TotalNights: nDays,
        InvoiceDetail: JSON.stringify(itemList),
        BalanceAmt: balanceAmt
    }
    if (itemList.length != 0) {
        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: `${getBaseURL()}/Folio/InsertFolioInvoice`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            success: function (data) {
                if (data.success) {
                    if (data.data != null) {
                        notify("success", "Success", data.message);
                        GetFolioDetail();
                        $('#FolioInvoice').html('');
                        $("#FolioInvoice").modal('hide');
                        let actionLogData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $('#FolioId').val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'FOLIO INVOICE',
                            OperationType_Term: 'INSERT',
                            EntityName: 'acc_invoice',
                            APIName: `${baseURL}/Folio/InsertFolioInvoice`,
                            MethodName: 'acc_Invoice_Insert',
                            NewJSON: JSON.stringify(input),
                            Narration: 'Folio Invoice for ' + $('#folioName').text() + ''
                        }
                        actionLog(actionLogData);
                    }
                    else {
                        $("#login_spinner").addClass('hide');
                        document.getElementById("generateInvoice").disabled = false;
                        notify("error", "Error", data.message);
                    }
                }
                else {
                    document.getElementById("generateInvoice").disabled = false;
                    $("#login_spinner").addClass('hide');
                    notify("error", "Error", data.message);
                }

            },
            error: function (response) {
                document.getElementById("generateInvoice").disabled = false;
                $("#login_spinner").addClass('hide');
                notify("error", "Error", response.message);
            }
        });
    }
    else {
        notify("error", "Error", "There is no Record for Insert");
        document.getElementById("generateInvoice").disabled = false;
        $("#login_spinner").addClass('hide');
    }

}

function openFolioInvoiceHistoryModal() {
    let folioId = $('#FolioId').val();
    let reservationId = $('#ReservationId').val();
    let folioName = $('#folioName').text();
    let memberId = $('#MemberId').val();
    let roomId = $('#RoomId').val();
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/FolioInvoiceHistory?${$.param({
        "data": getToken(), "folioId": folioId, "reservationId": reservationId,
        "folioName": folioName, "memberId": memberId, "roomId": roomId
    })}`;
    showLoader();
    window.location.href = url;
}

//For Invoice Payment
function openFolioInvoicePaymentModal() {
    let folioId = $('#FolioId').val();
    let reservationId = $('#ReservationId').val();
    let folioName = $('#folioName').text();
    let memberId = $('#MemberId').val();
    let roomId = $('#RoomId').val();
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/FolioInvoicePayment?${$.param({
        "data": getToken(), "folioId": folioId, "reservationId": reservationId,
        "folioName": folioName, "memberId": memberId, "roomId": roomId
    })}`;
    showLoader();
    window.location.href = url;
}

// History Model
function openHistoryModal(memberId, firstName, lastName, contactNo) {
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'PropertyId': gePropertyID(),
        'MemberId': memberId,
        'FirstName': firstName,
        'LastName': lastName,
        'ContactNo': contactNo
    }

    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberHistory',
        data: data,
        success: function (data) {
            $('#memberHistoryModal').html(data);
            $("#memberHistoryModal").modal('show');
        },
        error: function () {
            RemoveSkeleton($("#memberListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });

}

// Member  Profile
function fnMemberProfileOpenModal(MemberId) {
    BindSkeleton('line', $("#viewFolioListTable").parent());
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'MemberId': MemberId,
        'isNew': false
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberAddUpdate',
        data: data,
        success: function (data) {
            $('#memberModal').html(data);
            $("#memberModal").modal('show');
            $("#frmMember").removeData('validator');
            $("#frmMember").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmMember");
            $("#Add").addClass('hide');
            $("#Edit").removeClass('hide');
            $("#ShowMenu").removeClass('hide');
            RemoveSkeleton($("#viewFolioListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#viewFolioListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

// For Check Out Reservation
function CheckOutReservation(FolioID, ReservationID, MemberID) {
    $("#modalCheckOutReservation").html("");
    let data = {
        'FolioID': FolioID,
        'ReservationID': ReservationID,
        'MemberID': MemberID,
        'data': tokenvalue,
    };
    BindSkeleton('line', $("#reservationListTable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckOutReservation',

        data: data,
        success: function (data) {
            $("#modalCheckOutReservation").html(data);
            $("#modalCheckOutReservation").modal();
            RemoveSkeleton($("#reservationListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#reservationListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

// For Move Room
function FolioMooveRoom(reservationId) {
    $("#modalRoomAvailabilityMoveRoom").html("");
    let data = {
        'id': reservationId,
        'data': tokenvalue,
    };
    BindSkeleton('line', $("#tblRoomAvailability_wrapper"));
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/MoveRoom',
        data: data,
        success: function (data) {
            $("#modalRoomAvailabilityMoveRoom").html(data);
            $("#modalRoomAvailabilityMoveRoom").modal();
            RemoveSkeleton($("#tblRoomAvailability_wrapper"));
        },
        error: function () {
            RemoveSkeleton($("#tblRoomAvailability_wrapper"));
            notify("error", "Error", "Content Load Fail");
        }
    });
}

//ReservationHouseKeeping
function ResHouseKeeping(reservationId, roomId, folioName) {
    let reservationno = $('#foliono').text();
    let Roomno = $('#roomno').text();
    //let reservationno = $('#foliono').text();

    $.ajax({
        type: "POST",
        url: `/frontdesk/Folio/ReservationHouseKeeping?${$.param({ "reservationId": reservationId, "roomId": roomId, "folioName": folioName, "reservationno": reservationno, "Roomno": Roomno })}`,

        success: function (data) {
            $('#ReservationHouseKeepingmodel').html(data);
            $("#ReservationHouseKeepingmodel").modal('show');
            hkpReservationHouseKeeping(reservationId, roomId);
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeReservationHouseKeepingModal() {
    $('#ReservationHouseKeepingmodel').html('');
    $("#ReservationHouseKeepingmodel").modal('hide');
}

function hkpReservationHouseKeeping(reservationId, roomId) {
    BindSkeleton('line', $("#viewFolioHouseKeepTable").parent());

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ReservationID: reservationId,
        RoomID: roomId,

    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Housekeeping/GetReservationHouseKeepingList`,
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
                RemoveSkeleton($("#viewFolioHouseKeepTable").parent());
                if (data != null && data.data != null) {

                    var dataArray = [];
                    for (key in data.data) {
                        var CleanType_TermToAppend = "";

                        CleanType_TermToAppend += '<select id="resCleanTypeTerm_' + key + '" name="" onchange="hideshowsavebuttone(this)">';
                        if (data.data[key].CleanType_Term == 'Full') {
                            CleanType_TermToAppend += ' <option value="Full" Selected>Full</option>';
                            CleanType_TermToAppend += ' <option value="Minimal">Minimal</option>';
                        }
                        else {

                            CleanType_TermToAppend += ' <option value="Full" >Full</option>';
                            CleanType_TermToAppend += ' <option value="Minimal" Selected>Minimal</option>';
                        }
                        CleanType_TermToAppend += ' </select>';

                        var CleanTypeHouseKeeperNote = "";
                        if (data.data[key].HouseKeeperNote != null && data.data[key].HouseKeeperNote != '') {
                            CleanTypeHouseKeeperNote += '<input class="input-field-custom"  type="text" id="hkpNotsAdd_' + key + '" name="addnots" value=" ' + data.data[key].HouseKeeperNote + '" onchange="hideshowbuttone(this)">';
                        }
                        else {
                            CleanTypeHouseKeeperNote += '<input class="input-field-custom"  type="text" id="hkpNotsAdd_' + key + '" name="addnots" value="" onchange="hideshowbuttone(this)">';
                        }

                        var ActionToAppend = "";
                        ActionToAppend += '<a class="cursor-pointer hide" onclick="SaveReservationHouseKeeping(\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + key + '\')">Save</a>';

                        dataArray.push({ "HKPDate": data.data[key].HKPDate, "CleanType_Term": CleanType_TermToAppend, "hkpHouseKeeperNote": CleanTypeHouseKeeperNote, "action": ActionToAppend });

                    }
                    $('#viewFolioHouseKeepTable').DataTable({
                        data: dataArray,
                        columns: [
                            {
                                "data": "HKPDate",
                                "render": function (data, type, row, meta) {
                                    return $.fn.datepicker.DPGlobal.formatDate(new Date(data), getDateFormat(), "en");
                                }
                            },
                            {
                                "data": "CleanType_Term",
                            },
                            {
                                "data": "hkpHouseKeeperNote",
                            },
                            {
                                "data": "action",
                            }
                        ],
                        "ordering": false,
                        "bDestroy": false,
                        "paging": false,
                        "searching": false,
                        "bPaginate": false,
                        retrieve: true,
                    });

                }
                else {
                    $('#viewFolioHouseKeepTable').hide();
                    $('#norecoadpage').removeClass('hide');
                }
            }
            else {
                notify("error", "Error", data.message);
                RemoveSkeleton($("#viewFolioHouseKeepTable").parent());
            }


        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#viewFolioHouseKeepTable").parent());
        }
    });
}

function hideshowsavebuttone(obj) {
    $(obj).val();
    $(obj).parents("tr").find(".cursor-pointer.hide").removeClass("hide")
}

function hideshowbuttone(obj) {
    $(obj).val();
    $(obj).parents("tr").find(".cursor-pointer.hide").removeClass("hide")
}

function SaveReservationHouseKeeping(HKPReservationID, CompanyID, PropertyID, rowno) {

    let input = {
        CompanyID: CompanyID,
        PropertyID: PropertyID,
        HKPReservationID: HKPReservationID,
        CleanType_Term: $('#resCleanTypeTerm_' + rowno).val(),
        HouseKeeperNote: $('#hkpNotsAdd_' + rowno).val(),
    }
    $.ajax({
        type: "POST",
        url: `${baseURL}/Housekeeping/UpdateReservationHouseKeeping`,
        dataType: 'json',
        contentType: 'application/json;charset=utf-8',
        data: JSON.stringify(input),
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        beforeSend: function () {
            showSwitchDashboardSpinner("#btn_save");
        },
        success: function (data) {
            if (data.success) {
                notify("success", "Success", data.message);
            }
            else {
                hideSpinner("#btn_save");
                notify("error", "Error", data.message);
            }
        },
        error: function (err) {
            hideSpinner("#btn_save");
            notify("error", "Error", err.message);
        }
    });
}

