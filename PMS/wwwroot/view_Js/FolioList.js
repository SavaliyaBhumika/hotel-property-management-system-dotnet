const baseURL = getBaseURL();
const tokenvalue = getToken();
let url = `${baseURL}/Folio/GetFolioList`;

$(document).ready(function () {
    $('#folioQuickPostTable').DataTable({
        "paging": false,
        "searching": false,
        "ordering": true,
        "info": false
    });

    $('#folioRoomSetupListTable').DataTable({
        "paging": false,
        "searching": false,
        "ordering": true,
        "info": false
    });

    $('#folioExtendNameListTable').DataTable({
        "paging": false,
        "searching": false,
        "ordering": true,
        "info": false
    });

    $('#folioRoomDailyReserveListTable').DataTable({
        "paging": false,
        "searching": false,
        "ordering": true,
        "info": false
    });
});

function fnAdvSearch() {
    $(".advserach").toggle();
}

function fnClearSearch() {
    $("#txtName").val("");
    $("#txtFolioNo").val("");
    $("#txtRoomNo").val("");
    $("#ddlStatus").val("");
    fnSearch();
}

function fnSearch() {
    $(".advserach").hide();
    let status = $("#ddlStatus").val() == '' ? 'CheckIn' : $("#ddlStatus").val();
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        DisplayName: $("#txtName").val(),
        FolioNo: $("#txtFolioNo").val(),
        RoomNo: $("#txtRoomNo").val(),
        Status_Term: status
    };

    var folioTable = $("#folioListTable").DataTable({
        "pageLength": 100,
        "processing": false,
        //"language": {
        //    "processing": "Wait Data Are Loading...!!!"
        //},
        "serverSide": true,
        "orderMulti": false,
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        //"dom": "rtip",
        "order": [[0, "desc"]],
        "bFilter": false,
        "dom": "Blfrtip",
        "lengthChange": false,
        "buttons": [
            {
                extend: 'copy',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                }
            },
            {
                extend: 'csv',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                }
            },
            {
                extend: 'excel',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                }
            },
            {
                extend: 'pdf',
                className: 'buttonsToHide',
                footer: true,
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                },
                orientation: 'landscape'
            },
            {
                extend: 'print',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                }
            },
        ],
        "ajax": {
            "url": url,
            "type": "POST",
            'data': data,
            "datatype": "json",
            "headers": {
                'Authorization': 'Bearer ' + tokenvalue
            },
            "beforeSend": function () {
                BindSkeleton('line', $("#folioListTable").parent());
                $("#folioListTable").parent().addClass("min-height-for-table-with-actionmenu");
            },
            "error": function () {
                $("#folioListTable").parent().addClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#folioListTable").parent());
            },
            "dataFilter": function (data) {
                $("#folioListTable").parent().addClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#folioListTable").parent());
                data = jQuery.parseJSON(data);
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                var TotalRecords = 0;
                var IsExport = data.data.exportRole;
                if (IsExport == false) {
                    folioTable.buttons('.buttonsToHide').nodes().addClass('hide');
                }
                else {
                    folioTable.buttons('.buttonsToHide').nodes().removeClass('hide');
                }

                if (data.data.list.length > 0) {
                    TotalRecords = data.data.list[0].totalRecords;
                }
                var json = {
                    recordsTotal: TotalRecords,
                    recordsFiltered: TotalRecords,
                    data: data.data.list
                };
                return JSON.stringify(json);
            }
        },
        "columns": [
            { "data": "folioNo", "name": "folioNo" },
            {
                "data": "displayName", "name": "displayName",
                "render": function (data, type, row, meta) {

                    var Action = '<a class="cursor-pointer" onclick="ViewFolio(\'' + row.folioID + '\',\'' + row.reservationID + '\',\'' + row.displayName + '\',\'' + row.memberID + '\',\'' + row.roomID + '\')">' + row.displayName + '</a>';
                    return Action;
                }
            },
            { "data": "roomNo", "name": "roomNo", "className": "fw-boldest" },
            { "data": "roomTypeName", "name": "roomTypeName" },
            {
                "data": "checkInDate", "name": "checkInDate",
                "render": function (data, type, row, meta) {
                    return $.fn.datepicker.DPGlobal.formatDate(new Date(data.split("T")[0]), getDateFormat(), "en") + " - " + $.fn.datepicker.DPGlobal.formatDate(new Date(row.checkOutDate.split("T")[0]), getDateFormat(), "en");
                }
            },
            { "data": "status_Term", "name": "status_Term" },
            { "data": "messages", "name": "messages" },
            {
                "data": "balance", "name": "balance", "className": "text-align-right",
                "render": function (data, type, row, meta) {
                    if (row.balance < 0) {
                        return '<span class="text-danger">' + row.balance + ' </span>';
                    }
                    else {
                        return '<span>' + row.balance + ' </span>';
                    }
                }
            },
            {
                "data": "folioID", "name": "folioID", "className": "text-align-center", "render": function (data, type, row, meta) {
                    if (row.status_Term == 'CheckOut' || row.status_Term == 'Ideal') {
                        var Action = '';
                    }
                    else {
                        var Action = '<div class="dropdown dropleft show">';
                        Action += '<a class="btn action-dropdown-btn p-0" href="#" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                        Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                        Action += '</a>';
                        Action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="ViewFolio(\'' + data + '\',\'' + row.reservationID + '\',\'' + row.displayName + '\',\'' + row.memberID + '\',\'' + row.roomID + '\')">Open Folio</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';

                        if (row.status_Term == "CheckIn")
                            Action += '<li><a href="javascript:;" folioId="' + data + '" memberId="' + row.memberID + '" reservationId="' + row.reservationID + '" roomNo="' + row.roomNo + '" folioNo="' + row.folioNo + '" balance="' + row.balance + '" Name="' + row.displayName + '" onclick="QuickPostModal(this);">Quick Post</a></li>';

                        Action += '<li><a href="javascript:;" onclick="openRoomChargesModal(\'' + row.folioID + '\',\'' + row.reservationID + '\',\'' + row.roomID + '\',\'' + row.checkInDate + '\',\'' + row.checkOutDate + '\')">Room Charges</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="fnOpenmodalReservationPayment(\'' + row.reservationID + '\',\'' + row.folioID + '\',\'' + row.memberID + '\',\'' + row.checkInDate + '\',\'' + row.folioNo + '\')">Payment</a></li>';
                        Action += '<li><a href="javascript:;" onclick="openBankDetailModal(\'' + row.memberID + '\')">Payment Information</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="FolioMooveRoom(\'' + row.reservationID + '\');">Move Room</a></li>';
                        Action += '<li><a href="javascript:;" onclick="fnSearchReservationExtendReservation(\'' + row.reservationID + '\');">Extend Reservation</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="openFolioInvoicePaymentModal(\'' + row.folioID + '\',\'' + row.reservationID + '\',\'' + row.displayName + '\',\'' + row.memberID + '\',\'' + row.roomID + '\')">Invoice Payment</a></li>';
                        Action += '<li><a href="javascript:;" onclick="printStatement(\'' + row.folioID + '\',\'' + row.reservationID + '\',\'' + row.checkInDate + '\',\'' + row.checkOutDate + '\')">Print Folio</a></li>';
                        Action += '</ul>';
                       
                        Action += '</div>';
                        Action += '</div>';
                    }

                    return Action;
                }
            }
        ],
        'columnDefs': [{
            'targets': [8], // column index (start from 0)
            'orderable': false, // set orderable false for selected columns
        },
        {
            'targets': [6], // column index (start from 0)
            'orderable': false, // set orderable false for selected columns
        }]
    });


}

fnSearch();

function QuickPostModal(td) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'folioid': $(td).attr('folioId'),
        'reservationID': $(td).attr('reservationId'),
        'memberId': $(td).attr('memberId'),
        'roomNo': $(td).attr('roomNo'),
        'folioNo': $(td).attr('folioNo'),
        'name': $(td).attr('Name'),
        'balance': $(td).attr('balance')
    };
    showLoader();

    $.ajax({
        type: "POST",
        url: '/frontdesk/Quickpost/Quickpost',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        success: function (data) {

            $('#myModal').html(data);
            $('#myModal').modal({ backdrop: 'static', keyboard: true, show: true });
            hideLoader();
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            hideLoader();
        }
    });
}
function ViewFolio(folioId, reservationId, folioName, memberId, roomId) {
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/ViewFolio?${$.param({ "data": tokenvalue, "folioId": folioId, "reservationId": reservationId, "folioName": folioName, "memberId": memberId, "roomId": roomId })}`;

    window.location.href = url;

}

//For Payment Model
function fnOpenmodalReservationPayment(reservationId, folioId, memberId, checkInDate, ReservationNo) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    if (reservationId !== "" && folioId !== "" && checkInDate !== "") {
        fnGetReservationCalculateCheckInPayment({
            ReservationID: reservationId,
            FolioID: folioId,
            IsForCheckIn: false,
            CheckInDate: checkInDate
        });
        $("#modalFolioPayment").modal();
        $("#FolioId").val(folioId);
        $("#ReservationId").val(reservationId);
        $("#MemberId").val(memberId);
        $("#CheckInDate").val(checkInDate);
        $("#ReservationNo").val(ReservationNo);

    }
}

function fnCallSavePaymentFunctionFromBasePageWithPara() {
    if ($("#ReservationId").val() !== "" && $("#MemberId").val() !== "" && $("#FolioId").val() !== "") {
        fnSavePayment($("#ReservationId").val(), $("#FolioId").val(), $("#MemberId").val(), $("#ReservationNo").val());
        $('#modalFolioPayment').modal('hide');
    }
}

function redirectToList() {
    fnSearch();
}

//for Room Charges
function openRoomChargesModal(folioId, reservationId, roomId, firstDate, lastDate) {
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
            $('#modalRoomCharges').html(data);
            $('#modalRoomCharges').modal({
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
    $('#modalRoomCharges').html('');
    $("#modalRoomCharges").modal('hide');
}
function BindPageAllDll() {
    $.ajax({
        type: "POST",
        data: JSON.stringify({
            CompanyID: getEncryptedCompanyID(),
            CategoryName: "Reservation Status",
            PageNum: 1,
            PageSize: 9999
        }),
        url: `${baseURL}/ProjectTerm/GetProjectTermDDL`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            for (key in data.data) {
                $("#ddlStatus").append("<option value='" + data.data[key].termName + "'>" + data.data[key].termName + "</option>");
            }
            $("#ddlStatus").val("CheckIn")
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

BindPageAllDll();


//function Printclick(folioID, reservationID, checkInDate, checkOutDate) {
//    var base_url = window.location.origin;
//    var url = base_url + `/frontdesk/folio/PrintFolioStatement?${$.param({ "folioId": folioID, "reservationId": reservationID, "startDate": checkInDate, "endDate": checkOutDate})}`;
//    window.location.href = url;
//}

function printStatement(folioId, reservationId, checkInDate, checkOutDate) {
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/PrintFolioStatement?${$.param({ "folioId": folioId, "reservationId": reservationId, "startDate": checkInDate, "endDate": checkOutDate })}`;

    window.open(url, '_blank');
}

// For Move Room
function FolioMooveRoom(reservationId) {
    $("#modalRoomAvailabilityMoveRoom").html("");
    let data = {
        'id': reservationId,
        'data': getToken(),
    };
    BindSkeleton('line', $("#folioListTable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/MoveRoom',
        data: data,
        success: function (data) {
            $("#modalRoomAvailabilityMoveRoom").html(data);
            $("#modalRoomAvailabilityMoveRoom").modal();
            RemoveSkeleton($("#folioListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#folioListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnSearchReservationExtendReservation(rid) {
    $("#modalReservationSearchExtendReservation").html("");
    let data = {
        'id': rid,
        'data': getToken(),
    };
    BindSkeleton('line', $("#folioListTable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/ExtendReservation',
        data: data,
        success: function (data) {
            $("#modalReservationSearchExtendReservation").html(data);
            $("#modalReservationSearchExtendReservation").modal();
            RemoveSkeleton($("#folioListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#folioListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}
//For Invoice Payment
function openFolioInvoicePaymentModal(folioID, reservationID, displayName, memberID, roomID) {
    let folioId = folioID;
    let reservationId = reservationID;
    let folioName = displayName;
    let memberId = memberID;
    let roomId = roomID;
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/FolioInvoicePayment?${$.param({
        "data": getToken(), "folioId": folioId, "reservationId": reservationId,
        "folioName": folioName, "memberId": memberId, "roomId": roomId
    })}`;
    showLoader();
    window.location.href = url;
}