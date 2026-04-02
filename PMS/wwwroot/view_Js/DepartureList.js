$(window).on('load', function () {
    var todayDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en")
    checkOutDepartureList(todayDate);
});

function checkOutDepartureList(todayDate) {
    BindSkeleton('line', $('#departureListTable').parent());

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ToDaysDate: todayDate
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
                RemoveSkeleton($('#departureListTable').parent());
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
                            Action += '<li><a href="javascript:;" folioId="' + data.data[key].FolioID + '" memberId="' + data.data[key].MemberID + '" reservationId="' + data.data[key].ReservationID + '" roomNo="' + data.data[key].RoomNo + '" folioNo="' + data.data[key].FolioNo + '" Name="' + data.data[key].MemberName + '" onclick="QuickPostModal(this);">Quick Post</a></li>';
                        }
                        Action += '<li><a href="javascript:;" onclick="openRoomChargesModal(\'' + data.data[key].FolioID + '\',\'' + data.data[key].ReservationID + '\',\'' + data.data[key].RoomID + '\',\'' + data.data[key].CheckInDate + '\',\'' + data.data[key].CheckOutDate + '\')">Room Charges</a></li>';
                        
                        Action += '</ul>';
                        Action += '<ul>';
                        if (data.data[key].Status_Term.toUpperCase() === "CHECKIN") {
                            Action += '<li><a href="javascript:;" onclick=fnDepartureCheckOutReservation("' + data.data[key].FolioID + '","' + data.data[key].ReservationID + '","' + data.data[key].MemberID + '")>Check Out</a></li>';
                        }
                        else {
                            Action += '<li><a href="javascript:;" onclick=fnDepartureCheckOutAreNotValid() class="disabled">Check Out</a></li>';
                        }
                        Action += '</ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="fnOpenmodalReservationPayment(\'' + data.data[key].ReservationID + '\',\'' + data.data[key].FolioID + '\',\'' + data.data[key].MemberID + '\',\'' + data.data[key].CheckInDate + '\',\'' + data.data[key].ReservationNo + '\')">Payment</a></li>';
                        Action += '<li><a href="javascript:;" onclick="openBankDetailModal(\'' + data.data[key].MemberID + '\')">Payment Information</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="FolioMooveRoom(\'' + data.data[key].ReservationID + '\');">Move Room</a></li>';
                        Action += '<li><a href="javascript:;" onclick="fnSearchCheckOutExtendReservation(\'' + data.data[key].ReservationID + '\');">Extend Reservation</a></li>';
                        Action += '</ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="printStatement(\'' + data.data[key].FolioID + '\',\'' + data.data[key].ReservationID + '\',\'' + data.data[key].CheckInDate + '\',\'' + data.data[key].CheckOutDate + '\')">Print Folio</a></li>';
                        Action += '</ul>';
                        Action += '</div>';
                        Action += '</div >';

                        dataArray.push({ "ReservationNo": data.data[key].ReservationNo, "MemberName": data.data[key].MemberName, "RoomNo": data.data[key].RoomNo, "Payment": data.data[key].FolioBalance == null ? data.data[key].FolioBalance : data.data[key].FolioBalance.toFixed(2), "Action": Action });

                    }
                }
                else {
                    $('#departureListTable').hide();
                    $('#departureListTable').DataTable({
                        paging: false,
                        searching: false,
                        ordering: false,
                        info: false,
                        retrieve: true,
                    });
                    $('#norecoadpage').removeClass('hide');
                    //RemoveSkeleton($('#departureListTable').parent());
                }

                $('#departureListTable').DataTable({
                    data: dataArray,
                    columns: [
                        { "data": "ReservationNo" },
                        { "data": "MemberName" },
                        { "data": "RoomNo", "className": "fw-boldest" },
                        {
                            "data": "Payment",
                            "className": "text-align-right",
                            "orderable": false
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
                    retrieve: true,
                });

            }
            else {
                RemoveSkeleton($('#departureListTable').parent());
                notify("error", "Error", data.message);
            }

        },
        error: function (response) {
            notify("error", "Error", response.responseText);
            RemoveSkeleton($('#departureListTable').parent());
        }
    });
}

function QuickPostModal(td) {
    BindSkeleton('line', $('#departureListTable').parent());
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

            RemoveSkeleton($('#departureListTable').parent());
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            RemoveSkeleton($('#departureListTable').parent());
        }
    });
}

//For Payment Model
function fnOpenmodalReservationPayment(reservationId, folioId, memberId, checkInDate, ReservationNo) {
    if (reservationId !== "" && folioId !== "" && checkInDate !== "") {
        fnGetReservationCalculateCheckInPayment({
            ReservationID: reservationId /*$("#ReservationId").val()*/,
            FolioID: folioId /*$("#FolioId").val()*/,
            IsForCheckIn: false,
            CheckInDate: checkInDate /*$("#CheckInDate").val()*/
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

// For CheckOut
function fnDepartureCheckOutReservation(FolioID, ReservationID, MemberID) {
    $("#modalCheckOutReservation").html("");
    let data = {
        'FolioID': FolioID,
        'ReservationID': ReservationID,
        'MemberID': MemberID,
        'data': getToken(),
    };
    BindSkeleton('line', $('#departureListTable').parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckOutReservation',
        data: data,
        success: function (data) {
            $("#modalCheckOutReservation").html(data);
            $("#modalCheckOutReservation").modal().on('hidden.bs.modal', function () {
                $('#modalCheckOutReservation').html('');
            });;
            RemoveSkeleton($('#departureListTable').parent());
        },
        error: function () {
            RemoveSkeleton($('#departureListTable').parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnDepartureCheckOutAreNotValid() {
    notify("error", "Error", 'Invalid checkout opration');
}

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
    BindSkeleton('line', $('#departureListTable').parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/MoveRoom',
        data: data,
        success: function (data) {
            $("#modalRoomAvailabilityMoveRoom").html(data);
            $("#modalRoomAvailabilityMoveRoom").modal();
            RemoveSkeleton($('#departureListTable').parent());
        },
        error: function () {
            RemoveSkeleton($('#departureListTable').parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnSearchCheckOutExtendReservation(rid) {
    $("#modalCheckOutSearchExtendReservation").html("");
    let data = {
        'id': rid,
        'data': getToken(),
    };
    BindSkeleton('line', $("#departureListTable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/ExtendReservation',
        data: data,
        success: function (data) {
            $("#modalCheckOutSearchExtendReservation").html(data);
            $("#modalCheckOutSearchExtendReservation").modal();
            RemoveSkeleton($("#departureListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#departureListTable").parent());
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