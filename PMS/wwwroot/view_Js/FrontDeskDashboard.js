$(window).on('load', function () {
    var todaysDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en")
    //CollectionSummaryList(todaysDate);
    //StaticList(todaysDate);
    NoticeManagementList(todaysDate);
    GetTicketList();
});

function CollectionSummaryList(date) {
    BindSkeleton('line', $("#collectionSummaryTable").parent());

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ToDaysDate: date
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Widget/GetCollectionList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                RemoveSkeleton($("#collectionSummaryTable").parent());
                var collectionTableLine = 7;
                var dataArray = [];
                if (data != null && data.data.length > 0) {
                    for (key in data.data) {

                        collectionTableLine = collectionTableLine - 1;

                        dataArray.push({ "PaymentType": data.data[key].AccountName.toUpperCase(), "IN": data.data[key].IN == null ? data.data[key].IN : data.data[key].IN.toFixed(2), "OUT": data.data[key].OUT == null ? data.data[key].OUT : data.data[key].OUT.toFixed(2) });

                    }
                }
                else {
                    RemoveSkeleton($("#collectionSummaryTable").parent());
                }
                if (collectionTableLine > 0) {
                    for (var i = 0; i < collectionTableLine; i++) {
                        dataArray.push({ "PaymentType": "", "IN": "", "OUT": "" });
                    }
                }

                $('#collectionSummaryTable').DataTable({
                    data: dataArray,
                    paging: false,
                    searching: false,
                    ordering: false,
                    info: false,
                    columns: [
                        { "data": "PaymentType" },
                        {
                            "data": "IN",
                            "className": "text-align-right"
                        },
                        {
                            "data": "OUT",
                            "className": "text-align-right"
                        },
                    ],
                    order: [[1, 'asc']],
                    columnDefs: [
                        { orderable: false, targets: 0 },
                        { orderable: false, targets: -1 }
                    ],
                    retrieve: true,
                });
            }
            else {
                RemoveSkeleton($("#collectionSummaryTable").parent());
                notify("error", "Error", data.message);
            }

        },
        error: function (response) {
            notify("error", "Error", response.responseText);
            RemoveSkeleton($("#collectionSummaryTable").parent());
        }
    });

}

function StaticList(date) {
    BindSkeleton('line', $("#tblStatisticsList").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ToDaysDate: date
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Widget/GetStatesticsList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                RemoveSkeleton($("#tblStatisticsList").parent());
                if (data != null && data.data.length > 0) {
                    var StatisticsTotal = 0;
                    for (key in data.data) {

                        var Total = parseFloat(data.data[key].Charge);
                        StatisticsTotal = StatisticsTotal + Total;

                        $("#totalStatistics").text(StatisticsTotal.toFixed(2));

                        var div = '<div class="d-flex align-items-center justify-content-between">';
                        div += '<span>' + data.data[key].Status_Term + '</span>';
                        div += '<span>' + data.data[key].Charge.toFixed(2) + ' </span >';
                        div += '</div>';

                        $("#tblStatisticsList").append(div);
                    }

                }
                else {
                    $("#totalStatistics").text(0.00);
                }

            }
            else {
                RemoveSkeleton($("#tblStatisticsList").parent());
                notify("error", "Error", data.message);
            }
        },
        error: function (response) {
            RemoveSkeleton($("#tblStatisticsList").parent());
            notify("error", "Error", response.responseText);
        }
    });

}

function NoticeManagementList(date) {
    BindSkeleton('line', $('#noticeManagementListTable').parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ActionDate: date,
        Status_Term:'Open',
        start:1,
        length:1000
    }

    $.ajax({
        type: "POST",
        data: data,
        url: `${getBaseURL()}/Member/GetNoticeList`,
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                
                RemoveSkeleton($('#noticeManagementListTable').parent());
                var noticeTableLine = 7;
                var dataArray = [];
                if (data != null && data.data.length > 0) {
                    for (key in data.data) {
                        var Action = "";
                        if (data.data[key].NoticeType_Term.toUpperCase() == "EXTENSION") {
                            Action += '<a href="javascript:;" onclick="fnNoticeExtendReservation(\'' + data.data[key].ReservationID + '\');">Extend Reservation</a>';
                        }
                        if (data.data[key].NoticeType_Term.toUpperCase() === "CHECKOUT") {
                            Action += '<a href="javascript:;" onclick=fnNoticeCheckOutReservation("' + data.data[key].MemberFolioID + '","' + data.data[key].ReservationID + '","' + data.data[key].MemberID + '")>Check Out</a>';
                        }
                        if (data.data[key].NoticeType_Term.toUpperCase() === "MOVEROOM") {
                            Action += '<a href="javascript:;" onclick="fnNoticeFolioMoveRoom(\'' + data.data[key].ReservationID + '\');">Move Room</a>';
                        }

                        noticeTableLine = noticeTableLine - 1;

                        dataArray.push({ "ReservationNo": data.data[key].ReservationNo, "MemberName": data.data[key].MemberName, "RoomNo": data.data[key].RoomNo, "Action": Action });


                    }
                }

                if (noticeTableLine > 0) {
                    for (var i = 0; i < noticeTableLine; i++) {
                        dataArray.push({ "ReservationNo": "", "MemberName": "", "RoomNo": "", "Action": "" });
                    }
                }

                $('#noticeManagementListTable').DataTable().clear().destroy();

                $('#noticeManagementListTable').DataTable({
                    data: dataArray,
                    paging: false,
                    searching: false,
                    ordering: false,
                    sortable: false,
                    info: false,
                    columns: [
                        { "data": "ReservationNo" },
                        { "data": "MemberName" },
                        { "data": "RoomNo", "className": "fw-boldest" },
                        {
                            "data": "Action",
                            "className": "text-align-right",
                        }
                    ],
                    retrieve: true
                });

                $("#DashBoardArrivalDeparture #rm").removeClass("sorting_asc sorting_disabled");
            }
            else {
                RemoveSkeleton($('#noticeManagementListTable').parent());
                notify("error", "Error", data.message);
            }
        },
        error: function (response) {
            notify("error", "Error", response.responseText);
            RemoveSkeleton($('#noticeManagementListTable').parent());
        }
    });
}

// For Move Room
function fnNoticeFolioMoveRoom(reservationId) {
    $("#modalNoticeRoomAvailabilityMoveRoom").html("");
    let data = {
        'id': reservationId,
        'data': getToken(),
    };
    BindSkeleton('line', $('#noticeManagementListTable').parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/MoveRoom',
        data: data,
        success: function (data) {
            $("#modalNoticeRoomAvailabilityMoveRoom").html(data);
            $("#modalNoticeRoomAvailabilityMoveRoom").modal();
            RemoveSkeleton($('#noticeManagementListTable').parent());
        },
        error: function () {
            RemoveSkeleton($('#noticeManagementListTable').parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}


// For Extend Reservation
function fnNoticeExtendReservation(rid) {
    $("#modalNoticeSearchExtendReservation").html("");
    let data = {
        'id': rid,
        'data': getToken(),
    };
    BindSkeleton('line', $("#noticeManagementListTable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/ExtendReservation',
        data: data,
        success: function (data) {
            $("#modalNoticeSearchExtendReservation").html(data);
            $("#modalNoticeSearchExtendReservation").modal();
            RemoveSkeleton($("#noticeManagementListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#noticeManagementListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

// For CheckOut
function fnNoticeCheckOutReservation(MemberFolioID, ReservationID, MemberID) {
    $("#modalNoticeCheckOutReservation").html("");
    let data = {
        'FolioID': MemberFolioID,
        'ReservationID': ReservationID,
        'MemberID': MemberID,
        'data': getToken(),
    };
    BindSkeleton('line', $('#noticeManagementListTable').parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckOutReservation',
        data: data,
        success: function (data) {
            $("#modalNoticeCheckOutReservation").html(data);
            $("#modalNoticeCheckOutReservation").modal().on('hidden.bs.modal', function () {
                $('#modalNoticeCheckOutReservation').html('');
            });;
            RemoveSkeleton($('#noticeManagementListTable').parent());
        },
        error: function () {
            RemoveSkeleton($('#noticeManagementListTable').parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

