$(window).on('load', function () {
    var todayDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en")
    ArrivalList(todayDate, "");
    DepartureList(todayDate, "");
});

// Arrival List
function ArrivalList(date, id) {

    BindSkeleton('line', $(id + ' .arrivalTable').parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ToDaysDate: date
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Widget/GetArrivalList`,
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
                RemoveSkeleton($(id + ' .arrivalTable').parent());
                var arrivalTableLine = 7;
                var dataArray = [];
                if (data != null && data.data.length > 0) {
                    for (key in data.data) {
                        var Action = "";
                        var Status = "";
                       
                        Status += '<label class="status-label-alignment status-bg-img-' + data.data[key].reservationStatus_Term.replace(" ", "") + '" title = "' + data.data[key].reservationStatus_Term + '" ></label >';

                        var CheckInDate = new Date(data.data[key].checkInDate.split("T")[0]);
                        var TodayDate = new Date();

                        var TodayIsCheckInDate = false;
                        if (CheckInDate.getFullYear() === TodayDate.getFullYear() && CheckInDate.getMonth() === TodayDate.getMonth() && CheckInDate.getDate() === TodayDate.getDate()) {
                            TodayIsCheckInDate = true;
                        }


                        Action += '<div class="dropdown dropleft show">';
                        Action += '<a class="btn action-dropdown-btn p-0" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                        Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                        Action += '</a>';
                        Action += ' <div class="dropdown-menu action-dropdown dropdown-actionMenu" aria-labelledby="dropdownMenuLink" >';
                        Action += ' <ul>';
                        Action += '<li><a href="/frontdesk/Reservation/Details?id=' + data.data[key].reservationID + '&data=' + getToken() + '">Edit</a></li>';
                        Action += ' </ul>';
                        Action += '<ul>';
                        if (CheckInDate.getFullYear() === TodayDate.getFullYear() && CheckInDate.getMonth() === TodayDate.getMonth() && CheckInDate.getDate() === TodayDate.getDate()) {
                            Action += '<li><a href="javascript:;" onclick=fnNoShowReservation("' + data.data[key].reservationID + '","' + data.data[key].updateLog + '","' + data.data[key].reservationNo + '","' + id + '")>Mark as No-Show</a></li>';
                        }
                        if (CheckInDate.getFullYear() === TodayDate.getFullYear() && CheckInDate.getMonth() === TodayDate.getMonth() && CheckInDate.getDate() === TodayDate.getDate()) {
                            Action += '<li><a href="javascript:;" onclick=fnNonArrivalReservation("' + data.data[key].reservationID + '","' + data.data[key].updateLog + '","' + data.data[key].reservationNo + '","' + id + '")>Mark as Non-Arrival</a></li>';
                        }
                        if (data.data[key].reservationStatus_Term.toUpperCase() === "UNCONFIRMED" || data.data[key].reservationStatus_Term.toUpperCase() === "CONFIRMED" || data.data[key].reservationStatus_Term.toUpperCase() === "NO SHOW" || data.data[key].reservationStatus_Term.toUpperCase() === "NON ARRIVAL") {
                            Action += '<li><a onclick=fnArrivalDashboardCancelReservation("' + data.data[key].reservationID + '","' + id + '") href="javascript:;">Cancel Reservation</a></li>';
                        }
                        else {
                            Action += '<li><a onclick=fnArrivalDashboardCancelReservationAreNotValid("' + data.data[key].reservationID + '") href="javascript:;">Cancel Reservation</a></li>';
                        }
                        Action += '</ul>';
                        Action += '<ul>';
                        if (data.data[key].reservationStatus_Term.toUpperCase() !== "CHECKIN" && data.data[key].reservationStatus_Term.toUpperCase() !== "CHECKOUT" && data.data[key].reservationStatus_Term.toUpperCase() !== "CANCELLED" && TodayIsCheckInDate) {
                            Action += '<li><a href="javascript:;" onclick=fnArrivalDashboardCheckInReservation(\'' + data.data[key].reservationID + '\',\'' + id + '\')>Check In</a></li>';
                        }
                        else {
                            Action += '<li><a href="javascript:;" onclick=fnArrivalDashboardCheckInDateAreNotValid() class="disabled">Check In</a></li>';
                        }
                        Action += '<li><a href="javascript:;" onclick="sendConformationEmail(\'' + data.data[key].reservationID + '\')">Send Confirmation Letter</a></li>';
                        Action += '</ul>';
                        Action += '</div>';
                        Action += '</div >';

                        arrivalTableLine = arrivalTableLine - 1;

                        dataArray.push({ "ReservationNo": data.data[key].reservationNo, "MemberName": data.data[key].memberName, "RoomNo": data.data[key].roomNo, "Status": Status, "Action": Action });


                    }
                }
                else {
                    RemoveSkeleton($(id + ' .arrivalTable').parent());
                }
                if (arrivalTableLine > 0) {
                    for (var i = 0; i < arrivalTableLine; i++) {
                        dataArray.push({ "ReservationNo": "", "MemberName": "", "RoomNo": "", "Status": "", "Action": "" });
                    }
                }

                $((id + ' .arrivalTable').trim()).each(function () {
                    $(this).DataTable().clear().destroy();
                    $(this).DataTable({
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
                                "data": "Status",
                                "className": "table-color-text"
                            },
                            {
                                "data": "Action",
                                "className": "text-align-center",
                            }
                        ],
                        retrieve: true
                    });

                })

                $("#DashBoardArrivalDeparture #rm").removeClass("sorting_asc sorting_disabled");
                $("#arrival-departure-popup #rm").removeClass("sorting_asc sorting_disabled");

            }
            else {
                RemoveSkeleton($(id + ' .arrivalTable').parent());
                notify("error", "Error", data.message);
            }
        },
        error: function (response) {
            notify("error", "Error", response.responseText);
            RemoveSkeleton($(id + ' .arrivalTable').parent());
        }
    });
}

function fnArrivalDashboardCheckInReservation(id, tableId) {
    $("#modalCheckInReservation").html("");
    let data = {
        'id': id,
        'data': getToken(),
    };
    BindSkeleton('line', $(tableId + ' .arrivalTable').parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckInReservation',
        data: data,
        success: function (data) {
            $("#modalCheckInReservation").html(data);
            $("#modalCheckInReservation").modal();
            RemoveSkeleton($(tableId + ' .arrivalTable').parent());
        },
        error: function () {
            RemoveSkeleton($(tableId + ' .arrivalTable').parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnArrivalDashboardCheckInDateAreNotValid() {
    notify("error", "Error", 'Checkin Date Is Not Valid Or Already Checkin');
}

// Departure List
function DepartureList(date, id) {

    BindSkeleton('line', $(id + ' .departureSellTable').parent());

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ToDaysDate: date
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Widget/GetDepartureList`,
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
                RemoveSkeleton($(id + ' .departureSellTable').parent());
                var departureTableLine = 7;
                var dataArray = [];
                if (data != null && data.data.length > 0) {
                    for (key in data.data) {
                        var Action = "";

                        Action += '<div class="dropdown dropleft show">';
                        Action += '<a class="btn action-dropdown-btn p-0" href = "#" role = "button" id = "dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                        Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                        Action += '</a>';
                        Action += '<div class="dropdown-menu action-dropdown dropdown-actionMenu" aria-labelledby="dropdownMenuLink" >';
                        Action += '<ul>';
                        Action += '<li><a href="/frontdesk/folio/ViewFolio?folioId=' + data.data[key].FolioID + '&reservationId=' + data.data[key].ReservationID + '&roomId=' + data.data[key].RoomID + '"">Open Folio</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';

                        if (data.data[key].Status_Term == "CheckIn") {
                            Action += '<li><a href="javascript:;" folioId="' + data.data[key].FolioID + '" memberId="' + data.data[key].MemberID + '" reservationId="' + data.data[key].ReservationID + '" roomNo="' + data.data[key].RoomNo + '" folioNo="' + data.data[key].FolioNo + '" Name="' + data.data[key].MemberName + '"TableId="' + id + '" onclick="QuickPostModal(this);">Quick Post</a></li>';
                        }
                        Action += '<li><a href="javascript:;" onclick="openRoomChargesModal(\'' + data.data[key].FolioID + '\',\'' + data.data[key].ReservationID + '\',\'' + data.data[key].RoomID + '\',\'' + data.data[key].CheckInDate + '\',\'' + data.data[key].CheckOutDate + '\')">Room Charges</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';
                        if (data.data[key].Status_Term.toUpperCase() === "CHECKIN") {
                            Action += '<li><a href="javascript:;" onclick=fnCheckOutReservation("' + data.data[key].FolioID + '","' + data.data[key].ReservationID + '","' + data.data[key].MemberID + '","' + id + '")>Check Out</a></li>';
                        }
                        else {
                            Action += '<li><a href="javascript:;" onclick=fnCheckOutAreNotValid() class="disabled">Check Out</a></li>';
                        }
                        Action += '</ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="fnOpenmodalDeparturePayment(\'' + data.data[key].ReservationID + '\',\'' + data.data[key].FolioID + '\',\'' + data.data[key].MemberID + '\',\'' + data.data[key].CheckInDate + '\',\'' + data.data[key].ReservationNo + '\')">Payment</a></li>';
                        Action += '<li><a href="javascript:;" onclick="openBankDetailModal(\'' + data.data[key].MemberID + '\')">Payment Information</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="FolioMooveRoom(\'' + data.data[key].ReservationID + '\',\'' + id + '\');">Move Room</a></li>';
                        Action += '<li><a href="javascript:;" onclick="fnSearchDashboardExtendReservation(\'' + data.data[key].ReservationID + '\',\'' + id + '\');">Extend Reservation</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="printStatement(\'' + data.data[key].FolioID + '\',\'' + data.data[key].ReservationID + '\',\'' + data.data[key].CheckInDate + '\',\'' + data.data[key].CheckOutDate + '\')">Print Folio</a></li>';
                        Action += '</ul>';
                        Action += '</div>';
                        Action += '</div >';

                        departureTableLine = departureTableLine - 1;

                        dataArray.push({ "ReservationNo": data.data[key].ReservationNo, "MemberName": data.data[key].MemberName, "RoomNo": data.data[key].RoomNo, "Payment": data.data[key].FolioBalance == null ? data.data[key].FolioBalance : data.data[key].FolioBalance.toFixed(2), "Action": Action });

                    }
                }
                else {
                    RemoveSkeleton($(id + ' .departureSellTable').parent());
                }
                if (departureTableLine > 0) {
                    for (var i = 0; i < departureTableLine; i++) {
                        dataArray.push({ "ReservationNo": "", "MemberName": "", "RoomNo": "", "Payment": "", "Action": "" });
                    }
                }

                $((id + ' .departureSellTable').trim()).each(function () {
                    $(this).DataTable().clear().destroy();
                    $(this).DataTable({
                        data: dataArray,
                        paging: false,
                        searching: false,
                        ordering: false,
                        info: false,
                        columns: [
                            { "data": "ReservationNo" },
                            { "data": "MemberName" },
                            { "data": "RoomNo", "className": "fw-boldest" },
                            {
                                "data": "Payment",
                                "className": "text-align-right"
                            },
                            {
                                "data": "Action",
                                "className": "text-align-center",
                            }
                        ],
                        retrieve: true,
                    });

                });

                $("#DashBoardArrivalDeparture #rm1").removeClass("sorting_asc sorting_disabled");
                $("#arrival-departure-popup #rm1").removeClass("sorting_asc sorting_disabled");

            }
            else {
                RemoveSkeleton($(id + ' .departureSellTable').parent());
                notify("error", "Error", data.message);
            }

        },
        error: function (err) {
            notify("error", "Error", err.responseText);
            RemoveSkeleton($(id + ' .departureSellTable').parent());
        }
    });
}

function QuickPostModal(td) {
    BindSkeleton('line', $($(td).attr('tableId') + ' .departureSellTable').parent());
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'folioid': $(td).attr('folioId'),
        'reservationID': $(td).attr('reservationId'),
        'memberId': $(td).attr('memberId'),
        'roomNo': $(td).attr('roomNo') == "null" ? 0 : $(td).attr('roomNo'),
        'folioNo': $(td).attr('folioNo'),
        'name': $(td).attr('Name')
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/Quickpost/Quickpost',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        success: function (data) {

            $('#myModal').html(data);
            $('#myModal').modal({ backdrop: 'static', keyboard: true, show: true });
            RemoveSkeleton($($(td).attr('tableId') + ' .departureSellTable').parent());
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            RemoveSkeleton($($(td).attr('tableId') + ' .departureSellTable').parent());
        }
    });
}

//For Payment Model
function fnOpenmodalDeparturePayment(reservationId, folioId, memberId, checkInDate, ReservationNo) {
    if (reservationId !== "" && folioId !== "" && checkInDate !== "") {
        fnGetReservationCalculateCheckInPayment({
            ReservationID: reservationId /*$("#ReservationId").val()*/,
            FolioID: folioId /*$("#FolioId").val()*/,
            IsForCheckIn: false,
            CheckInDate: checkInDate /*$("#CheckInDate").val()*/
        });

        $("#modalDeparturePayment").modal();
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
        $('#modalDeparturePayment').modal('hide');
    }
}

// For CheckOut
function fnCheckOutReservation(FolioID, ReservationID, MemberID, tableId) {
    $("#modalCheckOutReservation").html("");
    let data = {
        'FolioID': FolioID,
        'ReservationID': ReservationID,
        'MemberID': MemberID,
        'data': getToken(),
    };
    BindSkeleton('line', $(tableId + ' .departureSellTable').parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckOutReservation',
        data: data,
        success: function (data) {
            $("#modalCheckOutReservation").html(data);
            $("#modalCheckOutReservation").modal().on('hidden.bs.modal', function () {
                $('#modalCheckOutReservation').html('');
            });;
            RemoveSkeleton($(tableId + ' .departureSellTable').parent());
        },
        error: function () {
            RemoveSkeleton($(tableId + ' .departureSellTable').parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnCheckOutAreNotValid() {
    notify("error", "Error", 'Invalid checkout opration');
}

// No-Show Reservation
function fnNoShowReservation(ReservationID, UpdateLog, ReservationNo, tableId) {
    let data = {
        'ReservationID': ReservationID,
        'CompanyID': getEncryptedCompanyID(),
        'PropertyID': gePropertyID(),
        'UpdateLog': UpdateLog,
        'UserID': getUserID(),
    };
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure you want to make <b> No-Show </b> RES# <b>" + ReservationNo + "</b>?",
        showCloseButton: true,
        showCancelButton: true,
        focusConfirm: false,
        confirmButtonText: "Yes",
        confirmButtonAriaLabel: "Thumbs up, great!",
        cancelButtonText: "Cancel",
        cancelButtonAriaLabel: "No",
        iconColor: '#eb090b',
        customClass: {
            confirmButton: 'swal2-deny'
        }
    }).then((result) => {
        if (result.isConfirmed) {
            if (ReservationID != null && ReservationID != undefined && ReservationID != "") {
                $.ajax({
                    type: "POST",
                    url: `${getBaseURL()}/Reservation/NoShowReservation`,
                    contentType: "application/json;charset=utf-8",
                    data: JSON.stringify(data),
                    dataType: "json",
                    beforeSend: function () {
                        BindSkeleton('line', $(tableId + ' .arrivalTable').parent());
                    },
                    headers: {
                        'Authorization': 'Bearer ' + getToken()
                    },
                    success: function (res) {
                        if (res.statusCode == 401) {
                            UnAuthorized();
                        }
                        else {
                            if (res.success) {
                                notify("success", "Success", res.message);
                                RemoveSkeleton($(tableId + ' .arrivalTable').parent());
                                $(tableId + ' .arrivalTable').DataTable().clear().destroy();
                                var todayNewDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en")
                                ArrivalList(todayNewDate, "");
                                ArrivalList($("#datesValue").val(), "#arrival-departure-popup");
                            }
                            else {
                                RemoveSkeleton($(tableId + ' .arrivalTable').parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($(tableId + ' .arrivalTable').parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

// Non Arrival Reservation
function fnNonArrivalReservation(ReservationID, UpdateLog, ReservationNo, tableId) {
    let data = {
        'ReservationID': ReservationID,
        'CompanyID': getEncryptedCompanyID(),
        'PropertyID': gePropertyID(),
        'UpdateLog': UpdateLog,
        'UserID': getUserID(),
    };
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure you want to make <b> Non-Arrival </b> RES# <b>" + ReservationNo + "</b>?",
        showCloseButton: true,
        showCancelButton: true,
        focusConfirm: false,
        confirmButtonText: "Yes",
        confirmButtonAriaLabel: "Thumbs up, great!",
        cancelButtonText: "Cancel",
        cancelButtonAriaLabel: "No",
        iconColor: '#eb090b',
        customClass: {
            confirmButton: 'swal2-deny'
        }
    }).then((result) => {
        if (result.isConfirmed) {
            if (ReservationID != null && ReservationID != undefined && ReservationID != "") {
                $.ajax({
                    type: "POST",
                    url: `${getBaseURL()}/Reservation/NonArrivalReservation`,
                    contentType: "application/json;charset=utf-8",
                    data: JSON.stringify(data),
                    dataType: "json",
                    beforeSend: function () {
                        BindSkeleton('line', $(tableId + ' .arrivalTable').parent());
                    },
                    headers: {
                        'Authorization': 'Bearer ' + getToken()
                    },
                    success: function (res) {
                        if (res.statusCode == 401) {
                            UnAuthorized();
                        }
                        else {
                            if (res.success) {
                                notify("success", "Success", res.message);
                                RemoveSkeleton($(tableId + ' .arrivalTable').parent());
                                $(tableId + ' .arrivalTable').DataTable().clear().destroy();
                                var todayNewDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en")
                                ArrivalList(todayNewDate, "");
                                ArrivalList($("#datesValue").val(), "#arrival-departure-popup");
                            }
                            else {
                                RemoveSkeleton($(tableId + ' .arrivalTable').parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($(tableId + ' .arrivalTable').parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

// Cancel Reservation
function fnArrivalDashboardCancelReservation(id, tableId) {
    $("#modalCancelReservation").html("");
    let data = {
        'id': id,
        'data': getToken(),
    };
    BindSkeleton('line', $(tableId + ' .arrivalTable').parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CancelReservation',
        data: data,
        success: function (data) {
            $("#modalCancelReservation").html(data);
            $("#modalCancelReservation").modal().on('hidden.bs.modal', function () {
                $('#modalCheckOutReservation').html('');
            });
            RemoveSkeleton($(tableId + ' .arrivalTable').parent());
        },
        error: function () {
            RemoveSkeleton($(tableId + ' .arrivalTable').parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnArrivalDashboardCancelReservationAreNotValid() {
    notify("error", "Error", 'Cancellation date is not valid or already cancel');
}

function sendConformationEmail(ReservationID) {
    $.ajax({
        type: "GET",
        url: `${getBaseURL()}/Reservation/SendConformationLetter?${$.param({ "reservationId": ReservationID })}`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {

            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else {
                if (data.success) {
                    notify("success", "Success", data.message);
                }
                else {
                    notify("error", "Error", data.message);
                }
                //let actionLogData = {
                //    CompanyID: getEncryptedCompanyID(),
                //    PropertyID: gePropertyID(),
                //    UserID: getUserID(),
                //    PageURL: window.location.href,
                //    AssociationType_Term: 'FLOOR',
                //    OperationType_Term: 'SELECT',
                //    EntityName: 'pro_floor',
                //    APIName: `${getBaseURL()}/Floor/GetFloorList`,
                //    MethodName: 'pro_floor_GetList',
                //    Narration: 'Get List of Floor'
                //}
                //actionLog(actionLogData);
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
        }
    });
}


function printStatement(folioId, reservationId, checkInDate, checkOutDate) {
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/PrintFolioStatement?${$.param({ "folioId": folioId, "reservationId": reservationId, "startDate": checkInDate, "endDate": checkOutDate })}`;

    window.open(url, '_blank');
}

// For Move Room
function FolioMooveRoom(reservationId, tableId) {
    $("#modalRoomAvailabilityMoveRoom").html("");
    let data = {
        'id': reservationId,
        'data': getToken(),
    };
    BindSkeleton('line', $(tableId + ' .departureSellTable').parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/MoveRoom',
        data: data,
        success: function (data) {
            $("#modalRoomAvailabilityMoveRoom").html(data);
            $("#modalRoomAvailabilityMoveRoom").modal();
            RemoveSkeleton($(tableId + ' .departureSellTable').parent());
        },
        error: function () {
            RemoveSkeleton($(tableId + ' .departureSellTable').parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnSearchDashboardExtendReservation(rid, tableId) {
    $("#modalDashboardSearchExtendReservation").html("");
    let data = {
        'id': rid,
        'data': getToken(),
    };
    BindSkeleton('line', $(tableId + ' .departureSellTable').parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/ExtendReservation',
        data: data,
        success: function (data) {
            $("#modalDashboardSearchExtendReservation").html(data);
            $("#modalDashboardSearchExtendReservation").modal();
            RemoveSkeleton($(tableId + ' .departureSellTable').parent());
        },
        error: function () {
            RemoveSkeleton($(tableId + ' .departureSellTable').parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

//for Room Charges
function openRoomChargesModal(folioId, reservationId, roomId, firstDate, lastDate) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    $.ajax({
        type: "POST",
        url: `/frontdesk/folio/PostAccommodationCharge?${$.param({ "token": getToken(), "folioId": folioId, "reservationId": reservationId, "roomId": roomId, "startDate": firstDate, "endDate": lastDate, "counterId": getCounterID() })}`,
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

