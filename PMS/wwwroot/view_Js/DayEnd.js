const baseURL = getBaseURL();
const tokenvalue = getToken();
let serviceChargeObj = [];

$(document).ready(function () {
    $('#CloseCounter').on('hidden.bs.modal', function () {
        GetAllOpenCounter('Close Counter');
        dayEndPrecheck();
        //let checkOutimg = $("#checkOutimg").data("valid");
        //let checkInimg = $("#checkInimg").data("valid");
        //let accomodationimg = $("#accomodationimg").data("valid");
        //let serviceimg = $("#serviceimg").data("valid");
        //let balanceimg = $("#balanceimg").data("valid");
        //let counterimg = $("#counterimg").data("valid");
        
    });
    dayEndPrecheck();
});

//For Check In
function checkinList(itemName) {

    let value = $("#checkInimg").data("valid");
    if (value == true) {
        notify("success", "Success", "No Check-In Pending Today");
        return false;
    }
    $('.hideshow-post').addClass('div-hide');
    let input = {
        ToDaysDate: new Date(),
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${getBaseURL()}/Widget/GetArrivalList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.success) {
                if (data != null && data.data != null) {
                    $('#selectItemName').text(itemName);
                    $('#dayEndDatatable').empty();
                    let action = '<thead><tr><th>Item</th><th>Action</th></tr></thead>';
                    action += '<tbody>';
                    for (key in data.data) {
                        if (data.data[key].reservationStatus_Term != 'CheckIn') {
                            action += '<tr>';
                            action += '<td>' + data.data[key].reservationNo + ' has not Check In yet</td>';
                            action += '<td>'
                            action += '<div class="dropdown dropleft show">';
                            action += '<a class="btn action-dropdown-btn p-0" href="#" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                            action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                            action += '</a>';
                            action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                            action += '<ul>';
                            action += '<li><a href="javascript:;" onclick="dayEndCheckInReservation(\'' + data.data[key].reservationID + '\')">Check In</a></li>';
                            action += '<li><a href="javascript:;" onclick="dayEndCancelReservation(\'' + data.data[key].reservationID + '\')">Cancel Reservation</a></li>';
                            action += '</ul>';
                            action += '</div>';
                            action += '</div>';
                            action += '</td>';
                            action += '</tr>';
                        }
                    }
                    action += '</tbody>';
                    $('#dayEndDatatable').append(action);
                }
                else {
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

function dayEndCheckInReservation(id) {
    $("#modalCheckInReservation").html("");
    let data = {
        'id': id,
        'data': tokenvalue,
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckInReservation',
        data: data,
        success: function (data) {
            $("#modalCheckInReservation").html(data);
            $("#modalCheckInReservation").modal();
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function dayEndCancelReservation(id) {
    $("#modalDayEndCancelReservation").html("");
    let data = {
        'id': id,
        'data': getToken(),
    };
    BindSkeleton('line', $("#dayEndDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CancelReservation',
        data: data,
        success: function (data) {
            $("#modalDayEndCancelReservation").html(data);
            $("#modalDayEndCancelReservation").modal().on('hidden.bs.modal', function () {
                $('#modalCheckOutReservation').html('');
            });
            RemoveSkeleton($("#dayEndDatatable").parent());
        },
        error: function () {
            RemoveSkeleton($("#dayEndDatatable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeCheckin() {
    dayEndPrecheck();
    checkinList('Check In');
}

//For Check Out
function checkOutDayEnd(itemName) {
    let value = $("#checkOutimg").data("valid");
    if (value == true) {
        notify("success", "Success", "No Check-Out Pending Today");
        $('#selectItemName').text('');
        return false;
    }
    $('.hideshow-post').addClass('div-hide');
    let input = {
        ToDaysDate: new Date(),
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${getBaseURL()}/Widget/GetDepartureList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.success) {
                if (data != null && data.data != null) {
                    $('#selectItemName').text(itemName);
                    $('#dayEndDatatable').empty();
                    let action = '<thead><tr><th>Item</th><th>Action</th></tr></thead>';
                    action += '<tbody>';
                    for (key in data.data) {
                        if (data.data[key].reservationStatus_Term != 'CheckIn') {
                            action += '<tr>';
                            action += '<td>' + data.data[key].ReservationNo + ' has not Check Out yet</td>';
                            action += '<td>'
                            action += '<div class="dropdown dropleft show">';
                            action += '<a class="btn action-dropdown-btn p-0" href="#" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                            action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                            action += '</a>';
                            action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                            action += '<ul>';
                            action += '<li><a href="javascript:;" onclick="dayEndExtendReservation(\'' + data.data[key].ReservationID + '\')">Check Out</a></li>';
                            action += '<li><a href="javascript:;" onclick="fnSearchReservationExtendReservation(\'' + data.data[key].ReservationID + '\')">Extend Reservation</a></li>';
                            action += '</ul>';
                            action += '</div>';
                            action += '</div>';
                            action += '</td>';
                            action += '</tr>';
                        }
                    }
                    action += '</tbody>';
                    $('#dayEndDatatable').append(action);
                }
                else {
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

function dayEndExtendReservation(rid) {
    $("#modalRoomAvailabilityExtendReservation").html("");
    let data = {
        'id': rid,
        'data': tokenvalue,
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/ExtendReservation',
        data: data,
        success: function (data) {
            $("#modalRoomAvailabilityExtendReservation").html(data);
            $("#modalRoomAvailabilityExtendReservation").modal();
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

//For Post Accomodation Charge
function accomodationcharges(itemName) {
    let value = $("#accomodationimg").data("valid");
    if (value == true) {
        notify("success", "Success", "No Accomodation Pending Today");
        $('#selectItemName').text('');
        return false;
    }
    $('.hideshow-post').addClass('div-hide');
    let input = {
        ServiceDate: new Date(),
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${getBaseURL()}/DayEnd/GetDayEndUnPostedAcomodationCharges`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.success) {
                if (data != null && data.data != null) {
                    $('#selectItemName').text(itemName);
                    $('#dayEndDatatable').empty();
                    let action = '<thead><tr><th>Item</th><th>Action</th></tr></thead>';
                    action += '<tbody>';
                    for (key in data.data) {
                        action += '<tr>';
                        action += '<td>' + data.data[key].ReservationNo + ' has Pending Accomodation</td>';
                        action += '<td id="accomodation_' + key + '"><a href="javascript:" onclick="postDayEndAccomodation(\'' + data.data[key].ReservationID + '\',\'' + data.data[key].ResBlockDateRateID + '\',\'' + key + '\')">Post</a></td>';
                        action += '</tr>';
                    }
                    action += '</tbody>';
                    $('#dayEndDatatable').append(action);
                }
                else {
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

function postDayEndAccomodation(reservationID, resBlockDateRateID, rowId) {
    let input = {
        ReservationID: reservationID,
        CounterID: getCounterID(),
        ResBlockDateRateID: resBlockDateRateID
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${getBaseURL()}/ReservationTransaction/PostAccommodationCharge`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.success) {
                $('#accomodation_' + rowId + '').html('Posted');
                notify("success", "Success", data.message);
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

//For Post Service Charge
function servicecharges(itemName) {
    let value = $("#serviceimg").data("valid");
    if (value == true) {
        notify("success", "Success", "No Service Charge Pending Today");
        $('#selectItemName').text('');
       return false;
    }
    let input = {
        ServiceDate: new Date(),
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${getBaseURL()}/DayEnd/GetDayEndUnPostedserviceCharges`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.success) {
                if (data != null && data.data != null) {
                    serviceChargeObj = data.data;
                    $('#selectItemName').text(itemName);
                    $('.hideshow-post').removeClass('div-hide');
                    $('#dayEndDatatable').empty();
                    let action = '<thead><tr><th>Item</th><th>Action</th></tr></thead>';
                    action += '<tbody>';
                    for (key in data.data) {
                        action += '<tr>';
                        action += '<td>' + data.data[key].ReservationNo + ' has Pending Service</td>';
                        action += '<td id="service_' + key + '"><a href="javascript:" onclick="postDayEndService(\'' + data.data[key].ReservationID + '\',\'' + data.data[key].ResServiceID + '\',\'' + data.data[key].ServiceDate + '\',\'' + data.data[key].MemberName + '\',\'' + key + '\')">Post</a></td>';
                        action += '</tr>';
                    }
                    action += '</tbody>';
                    $('#dayEndDatatable').append(action);
                }
                else {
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

function postDayEndService(reservationID, resServiceID, serviceDate, memberName, rowId) {
    let input = {
        ReservationID: reservationID,
        CounterID: getCounterID(),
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
                $('#service_' + rowId + '').html('Posted');
                let index = serviceChargeObj.findIndex(x => x.ResServiceID === resServiceID);
                serviceChargeObj.splice(index, 1);

                notify("success", "Success", data.message);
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
                    Narration: 'Post Service Charge for  ' + memberName + ''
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

function postDayEndBulkService() {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }

    showLoader();
    let itemList = [];
    let reservationID = '';
    let memberName = '';
    for (var i = 0; i < serviceChargeObj.length; i++) {
        reservationID = serviceChargeObj[i].ReservationID;
        memberName = serviceChargeObj[i].MemberName;
        let CounterID = getCounterID();
        let ResServiceID = serviceChargeObj[i].ResServiceID;
        let ServiceDate = serviceChargeObj[i].ServiceDate;
        let addWarehouse = { "ReservationID": reservationID, "CounterID": CounterID, "ResServiceID": ResServiceID, "ServiceDate": ServiceDate, "key": i };
        itemList.push(addWarehouse);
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
        success: function (data) {
            if (data.success) {
                let dataArray = $("#dayEndDatatable").find('tr');
                let lenth = parseInt(dataArray.length);
                for (var j = 0; j < lenth; j++) {
                    $('#service_' + j + '').html('Posted');
                }
                serviceChargeObj.empty();
                $('.hideshow-post').addClass('div-hide');

                hideLoader();
                notify("success", "Success", data.message);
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
                    Narration: 'Post Bulk Service Charge for  ' + memberName + ''
                }
                actionLog(actionLogData);
            }
            else {
                notify("error", "Error", data.message);
                hideLoader();
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

//For A/C Balance


//For Close Counter
function GetAllOpenCounter(itemName) {

    dayEndPrecheck();
    let checkOutimg = $("#checkOutimg").data("valid");
    let checkInimg = $("#checkInimg").data("valid");
    let accomodationimg = $("#accomodationimg").data("valid");
    let serviceimg = $("#serviceimg").data("valid");
    let balanceimg = $("#balanceimg").data("valid");
    if (!checkOutimg || !checkInimg || !accomodationimg || !serviceimg || !balanceimg) {
        notify("error", "Error", "Please Complete All Other Pending Charges");
        return false;
    }

    let value = $("#counterimg").data("valid");
    if (value == true) {
        notify("success", "Success", "No Open Counter Today");
        $('#selectItemName').text('');
        return false;
    }
    PingCounterClose();
    $('.hideshow-post').addClass('div-hide');
    let input = {
        Location_Term: 'Frontdesk',
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${getBaseURL()}/Counter/GetAllOpenCounters`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.success) {
                if (data != null && data.data != null) {
                    serviceChargeObj = data.data;
                    $('#selectItemName').text(itemName);
                    $('#dayEndDatatable').empty();
                    let action = '<thead><tr><th>Item</th><th>Action</th></tr></thead>';
                    action += '<tbody>';
                    for (key in data.data) {
                        action += '<tr>';
                        action += '<td>' + data.data[key].counterDetail + ' is Open yet</td>';
                        action += '<td id="counter_' + key + '"><a href="javascript:" onclick="closeOpenCounter(event,\'' + data.data[key].counterID + '\',\'' + data.data[key].userID + '\',\'' + key + '\')">Close</a></td>';
                        action += '</tr>';
                    }
                    action += '</tbody>';
                    $('#dayEndDatatable').append(action);
                }
                else {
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

function closeOpenCounter(e, counterId,userId) {

    if (counterId == getCounterID()) {
        e.preventDefault();
        Swal.fire({
            title: "<strong> Confirm ?  </strong>",
            icon: "question",
            html:
                "This is Your Login Counter. Make Sure You Close All Other Counter",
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
                $.ajax({
                    type: "POST",
                    url: `/home/CloseCounter?${$.param({ "counterId": counterId })}`,
                    processData: false,
                    contentType: false,
                    cache: false,
                    success: function (data) {
                        $('#CloseCounter').html(data);
                        $("#CloseCounter").modal({
                            backdrop: 'static',
                            keyboard: true,
                            show: true
                        });
                    },
                    error: function () {
                        notify("error", "Error", "Content Load Fail");
                        return false;
                    }
                });
            }
        });
    }
    else {
        $.ajax({
            type: "POST",
            url: `/home/CloseCounter?${$.param({ "counterId": counterId, "userId": userId})}`,
            processData: false,
            contentType: false,
            cache: false,
            success: function (data) {
                $('#CloseCounter').html(data);
                $("#CloseCounter").modal({
                    backdrop: 'static',
                    keyboard: true,
                    show: true
                });

                hideLoader();
            },
            error: function () {
                notify("error", "Error", "Content Load Fail");
                hideLoader();

                return false;
            }
        });
    }

}

//For Save Day End
function saveDayEnd() {
    var note = $('#closecounterRemark').val();
    if (note != null && note != '') {
        $.ajax({
            type: "GET",
            url: `${getBaseURL()}/DayEnd/SaveDayEnd?${$.param({ "note": note })}`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            beforeSend: function () {
                showSpinner('#saveDayEnd');
            },
            success: function (data) {
                if (data.success) {
                    hideSpinner('#saveDayEnd');
                    notify("success", "Success", data.message);
                    window.location.href = '/property/index';
                }
                else {
                    hideSpinner('#saveDayEnd');
                    notify("error", "Error", data.message);
                }

            },
            error: function (response) {
                notify("error", "Error", response.message);
                hideSpinner('#saveDayEnd');
            }
        });
    }
    else {
        notify("error", "Error", "Note Should not be Null");
    }
}

//For Pre Check
function dayEndPrecheck() {
    $.ajax({
        type: "GET",
        url: `${getBaseURL()}/DayEnd/GetDayEndList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        beforeSend: function () {
            showPreCheckSpinner('#btn_pre_check');
        },
        success: function (data) {
            if (data.success) {
                if (data.data != null) {
                    if (data.data.isCheckOut) {
                        $('#checkOutimg').attr('src', '../../media/local-images/icons/status-confirm.svg');
                        $('#checkOutimg').data('valid', true);
                    }
                    else {
                        $('#checkOutimg').attr('src', '../../media/local-images/icons/status-unConfirm.svg');
                        $('#checkOutimg').data('valid', false);
                    }
                    if (data.data.isCheckIn) {
                        $('#checkInimg').attr('src', '../../media/local-images/icons/status-confirm.svg');
                        $('#checkInimg').data('valid', true);
                    }
                    else {
                        $('#checkInimg').attr('src', '../../media/local-images/icons/status-unConfirm.svg');
                        $('#checkInimg').data('valid', false);
                    }
                    if (data.data.isAccomodation) {
                        $('#accomodationimg').attr('src', '../../media/local-images/icons/status-confirm.svg');
                        $('#accomodationimg').data('valid', true);
                    }
                    else {
                        $('#accomodationimg').attr('src', '../../media/local-images/icons/status-unConfirm.svg');
                        $('#accomodationimg').data('valid', false);
                    }
                    if (data.data.isService) {
                        $('#serviceimg').attr('src', '../../media/local-images/icons/status-confirm.svg');
                        $('#serviceimg').data('valid', true);
                    }
                    else {
                        $('#serviceimg').attr('src', '../../media/local-images/icons/status-unConfirm.svg');
                        $('#serviceimg').data('valid', false);
                    }
                    if (data.data.isBalance) {
                        $('#balanceimg').attr('src', '../../media/local-images/icons/status-confirm.svg');
                        $('#balanceimg').data('valid', true);
                    }
                    else {
                        $('#balanceimg').attr('src', '../../media/local-images/icons/status-unConfirm.svg');
                        $('#balanceimg').data('valid', false);
                    }
                    if (data.data.isOpenCounter) {
                        $('#counterimg').attr('src', '../../media/local-images/icons/status-confirm.svg');
                        $('#counterimg').data('valid', true);
                    }
                    else {
                        $('#counterimg').attr('src', '../../media/local-images/icons/status-unConfirm.svg');
                        $('#counterimg').data('valid', false);
                    }
                    if (data.data.isCheckOut && data.data.isCheckIn && data.data.isAccomodation && data.data.isService && data.data.isBalance && data.data.isOpenCounter) {
                        $('#saveDayEnd').attr('disabled', false);
                    }
                    //notify("success", "Success", "Pre Check Complete");
                    hideSpinner('#btn_pre_check');
                }
                else {
                    notify("error", "Error", data.message);
                    hideSpinner('#btn_pre_check');
                }
            }
            else {
                notify("error", "Error", data.message);
                hideSpinner('#btn_pre_check');
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
            hideSpinner('#btn_pre_check');
        }
    });
}


function showPreCheckSpinner(id) {
    $(id).prop('disabled', true);
    $(id).attr("data-text", $(id).text().trim())
    $(id).html('Pre Check<span><img class="white-loader " src="../../../media/local-images/loader/loader.svg" /></span>')
}

//For Day End History
function dayEndHistory() {
    $.ajax({
        type: "POST",
        url: `../DayEnd/DayEndHistory`, 
        data:"html",
        cache: false,
        success: function (data) {
            $('#modalDayEndHistory').html(data);
            $("#modalDayEndHistory").modal({
                backdrop: 'static',
                keyboard: true,
                show: true
            });
            $("[data-convert-date]").each(function () {
                if ($(this).attr("data-convert-date") != "") {
                    $(this).text($.fn.datepicker.DPGlobal.formatDate(new Date($(this).attr("data-convert-date")), getDateFormat(), "en"))
                }
            });

        },
        error: function (err) {
            notify("error", "Error", "Content Load Fail");
            hideLoader();

            return false;
        }
    });
}

function closeDayEndHistoryModal() {
    $('#modalDayEndHistory').html('');
    $("#modalDayEndHistory").modal('hide');
}

//For Extend Reservation
function fnSearchReservationExtendReservation(rid) {
    $("#modalDayEndExtendReservation").html("");
    let data = {
        'id': rid,
        'data': getToken(),
    };
    BindSkeleton('line', $("#dayEndDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/ExtendReservation',
        data: data,
        success: function (data) {
            $("#modalDayEndExtendReservation").html(data);
            $("#modalDayEndExtendReservation").modal();
            RemoveSkeleton($("#dayEndDatatable").parent());
        },
        error: function () {
            RemoveSkeleton($("#dayEndDatatable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}