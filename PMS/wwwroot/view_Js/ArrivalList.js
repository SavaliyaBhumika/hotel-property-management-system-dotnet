$(window).on('load', function () {
    var todayNewDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en")
    checkInArrivalList(todayNewDate);
});

function checkInArrivalList(todayNewDate) {

    BindSkeleton('line', $('#arrivalListTable').parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ToDaysDate: todayNewDate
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
                RemoveSkeleton($('#arrivalListTable').parent());
                var dataArray = [];
                if (data != null && data.data.length > 0) {
                    for (key in data.data) {
                        var Action = "";
                        var Status = "";
                        //var SvgName = "";
                        //if (data.data[key].reservationStatus_Term == 'UnConfirmed' || data.data[key].reservationStatus_Term == 'Cancelled') {
                        //    SvgName += "status-unConfirm";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'Confirmed') {
                        //    SvgName += "status-confirm";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'Arrival') {
                        //    SvgName += "status-arrival";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'Departure') {
                        //    SvgName += "status-departure";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'CheckIn') {
                        //    SvgName += "status-checkIn";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'CheckOut') {
                        //    SvgName += "status-checkOut";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'Guaranteed') {
                        //    SvgName += "status-guarented";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'Non Arrival') {
                        //    SvgName += "status-nonArrival";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'Waiting') {
                        //    SvgName += "status-waitingList";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'In House') {
                        //    SvgName += "status-inHouse";
                        //}
                        //else if (data.data[key].reservationStatus_Term == 'No Show') {
                        //    SvgName += "status-guarented";
                        //}
                        //Status += '<img src="../../media/local-images/icons/' + SvgName + '.svg" title="' + data.data[key].reservationStatus_Term + '"/>';
                        Status += '<label class="status-label-alignment status-bg-img-' + data.data[key].reservationStatus_Term.replace(" ", "") + '" title = "' + data.data[key].reservationStatus_Term + '" ></label >';

                        var CheckInDate = new Date(data.data[key].checkInDate.split("T")[0]);
                        var TodayDate = new Date();

                        var TodayIsCheckInDate = false;
                        if (CheckInDate.getFullYear() === TodayDate.getFullYear() && CheckInDate.getMonth() === TodayDate.getMonth() && CheckInDate.getDate() === TodayDate.getDate()) {
                            TodayIsCheckInDate = true;
                        }

                        Action += '<div class="dropdown dropleft show">';
                        Action += '<a class="btn action-dropdown-btn p-0 openDropdownMenu"  role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                        Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                        Action += '</a>';
                        Action += ' <div class="dropdown-menu action-dropdown dropdown-actionMenu openActionMenu" aria-labelledby="dropdownMenuLink" >';
                        Action += ' <ul>';
                        Action += '<li><a href="/frontdesk/Reservation/Details?id=' + data.data[key].reservationID + '&data=' + getToken() + '">Edit</a></li>';
                        Action += ' </ul>';
                        Action += '<ul>';
                        if (CheckInDate.getFullYear() === TodayDate.getFullYear() && CheckInDate.getMonth() === TodayDate.getMonth() && CheckInDate.getDate() === TodayDate.getDate()) {
                            Action += '<li><a href="javascript:;" onclick=fnNoShowArrivalReservation("' + data.data[key].reservationID + '","' + data.data[key].updateLog + '","' + data.data[key].reservationNo + '")>Mark as No-Show</a></li>';
                        }
                        if (CheckInDate.getFullYear() === TodayDate.getFullYear() && CheckInDate.getMonth() === TodayDate.getMonth() && CheckInDate.getDate() === TodayDate.getDate()) {
                            Action += '<li><a href="javascript:;" onclick=fnNonArrivalReservation("' + data.data[key].reservationID + '","' + data.data[key].updateLog + '","' + data.data[key].reservationNo + '")>Mark as Non-Arrival</a></li>';
                        }
                        if (data.data[key].reservationStatus_Term.toUpperCase() === "UNCONFIRMED" || data.data[key].reservationStatus_Term.toUpperCase() === "CONFIRMED" || data.data[key].reservationStatus_Term.toUpperCase() === "NO SHOW" || data.data[key].reservationStatus_Term.toUpperCase() === "NON ARRIVAL") {
                            Action += '<li><a onclick=fnArrivalCancelReservation("' + data.data[key].reservationID + '") href="javascript:;">Cancel Reservation</a></li>';
                        }
                        else {
                            Action += '<li><a onclick=fnArrivalCancelReservationAreNotValid("' + data.data[key].reservationID + '") href="javascript:;">Cancel Reservation</a></li>';
                        }
                        Action += '</ul>';
                        Action += '<ul>';
                        if (data.data[key].reservationStatus_Term.toUpperCase() !== "CHECKIN" && data.data[key].reservationStatus_Term.toUpperCase() !== "CHECKOUT" && data.data[key].reservationStatus_Term.toUpperCase() !== "CANCELLED" && TodayIsCheckInDate) {
                            Action += '<li><a href="javascript:;" onclick=fnArrivalCheckInReservation("' + data.data[key].reservationID + '")>Check In</a></li>';
                        }
                        else {
                            Action += '<li><a href="javascript:;" onclick=fnArrivalCheckInDateAreNotValid() class="disabled">Check In</a></li>';
                        }
                        Action += '<li><a href="javascript:;" onclick="sendConformationEmail(\'' + data.data[key].reservationID + '\')">Send Confirmation Letter</a></li>';
                        Action += '</ul>';
                        Action += '</div>';
                        Action += '</div >';

                        dataArray.push({ "ReservationNo": data.data[key].reservationNo, "MemberName": data.data[key].memberName, "RoomNo": data.data[key].roomNo, "Status": Status, "Action": Action });
                    }
                }
                else {

                    $('#arrivalListTable').hide();
                    $('#arrivalListTable').DataTable({
                        paging: false,
                        searching: false,
                        ordering: false,
                        info: false,
                        retrieve: true,
                    });
                    $('#norecoadpage').removeClass('hide');

                    //RemoveSkeleton($('#arrivalListTable').parent());
                }

                $('#arrivalListTable').DataTable({
                    data: dataArray,
                    columns: [
                        { "data": "ReservationNo" },
                        { "data": "MemberName" },
                        { "data": "RoomNo", "className": "fw-boldest" },
                        {
                            "data": "Status",
                            "className": "table-color-text",
                        },
                        {
                            "data": "Action",
                            "className": "text-align-center",
                        }
                    ],
                    order: [[0, "desc"]],
                    columnDefs: [
                        { orderable: false, targets: -2 },
                        { orderable: false, targets: -1 }
                    ],
                    retrieve: true
                });
            }
            else {
                RemoveSkeleton($('#arrivalListTable').parent());
                notify("error", "Error", data.message);
            }
        },
        error: function (response) {
            notify("error", "Error", response.responseText);
            RemoveSkeleton($('#arrivalListTable').parent());
        }
    });
}


function fnArrivalCheckInReservation(id) {
    $("#modalCheckInReservation").html("");
    let data = {
        'id': id,
        'data': getToken(),
    };
    BindSkeleton('line', $("#arrivalListTable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckInReservation',
        data: data,
        success: function (data) {
            $("#modalCheckInReservation").html(data);
            $("#modalCheckInReservation").modal();
            RemoveSkeleton($("#arrivalListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#arrivalListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnArrivalCheckInDateAreNotValid() {
    notify("error", "Error", 'Checkin Date Is Not Valid Or Already Checkin');
}

function fnNoShowArrivalReservation(ReservationID, UpdateLog, ReservationNo) {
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
                        BindSkeleton('line', $("#arrivalListTable").parent());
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
                                RemoveSkeleton($("#arrivalListTable").parent());
                                $('#arrivalListTable').DataTable().clear().destroy();
                                var todayNewDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en")
                                checkInArrivalList(todayNewDate);
                            }
                            else {
                                RemoveSkeleton($("#arrivalListTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#arrivalListTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function fnNonArrivalReservation(ReservationID, UpdateLog, ReservationNo) {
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
                        BindSkeleton('line', $("#arrivalListTable").parent());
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
                                RemoveSkeleton($("#arrivalListTable").parent());
                                $('#arrivalListTable').DataTable().clear().destroy();
                                var todayNewDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en")
                                checkInArrivalList(todayNewDate);
                            }
                            else {
                                RemoveSkeleton($("#arrivalListTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#reservationListTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}


function fnArrivalCancelReservation(id) {
    $("#modalCancelReservation").html("");
    let data = {
        'id': id,
        'data': getToken(),
    };
    BindSkeleton('line', $("#arrivalListTable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CancelReservation',
        data: data,
        success: function (data) {
            $("#modalCancelReservation").html(data);
            $("#modalCancelReservation").modal().on('hidden.bs.modal', function () {
                $('#modalCheckOutReservation').html('');
            });
            RemoveSkeleton($("#arrivalListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#arrivalListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnArrivalCancelReservationAreNotValid() {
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