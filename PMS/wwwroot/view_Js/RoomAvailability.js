const baseURL = getBaseURL();
const tokenvalue = getToken();
//let url = `${baseURL}/Reservation/GetReservationList`;
$("#tblRoomAvailabilityContainer").css("height", $(".content.d-flex.flex-column.flex-column-fluid").height() - $("#pageHeader").height() - 40);

$('#txtMonthYaer').datetimepicker({
    format: getDateFormat(),
    todayHighlight: true,
    weekStart: 0,
    autoclose: true,
    multidate: false,
    minView: 2,
    pickTime: false
});
$("#txtMonthYaer").datetimepicker("update", new Date())

$(document).ready(function () {
    $('#ddlRoomNo').select2();
    BindPageAllDll();
    fnSearch();
})

function BindPageAllDll() {
    $.ajax({
        type: "POST",
        data: JSON.stringify({
            CompanyID: getEncryptedCompanyID(),
            PropertyID: gePropertyID(),
            PageNum: 1,
            PageSize: 9999
        }),
        url: `${baseURL}/RoomType/GetRoomTypeListDDL`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            for (key in data.data) {
                $("#ddlRoomType").append("<option value='" + data.data[key].roomTypeID + "'>" + data.data[key].roomTypeName + "</option>");
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

function fnClearSearch() {
    $("#ddlRoomType").val("");
    $("#ddlRoomNo").val("");
    $("#select2-ddlRoomNo-container").text("")
    $("#select2-ddlRoomNo-container").text("Room No")
    fnSearch();
}

function fnSearch() {
    $("#tblRoomAvailabilityContainer").empty();
    var TodayDate = new Date($('#txtMonthYaer').datetimepicker("getDate"));
    var StartDate = new Date(TodayDate.getFullYear(), TodayDate.getMonth(), 2);
    var EndDate = new Date(TodayDate.getFullYear(), TodayDate.getMonth(), 1);
    EndDate = new Date(EndDate.setMonth(EndDate.getMonth() + 1));
    /*EndDate = new Date(EndDate.setDate(EndDate.getDate() - 1));*/
    BindSkeleton('line', $("#tblRoomAvailabilityContainer"));
    $.ajax({
        type: "POST",
        data: JSON.stringify({
            StartDate: StartDate,
            EndDate: EndDate,
            RoomTypeID: $("#ddlRoomType").val(),
            RoomID: $("#ddlRoomNo").val(),
            IsOnlyOccupiedRooms: false
        }),
        url: `${baseURL}/Widget/GetReservationCalendar`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            RemoveSkeleton($("#tblRoomAvailabilityContainer"));
            if (data.success) {
                if (data.data.length > 0) {
                    BindDataInTable(data.data);
                }
            }

        },
        error: function (response) {
            RemoveSkeleton($("#tblRoomAvailabilityContainer"));
            notify("error", "Error", response.message);
        }
    });
}


function BindDataInTable(data) {
    var TodayDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en");

    var MenuItemNoShow = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_MakeAsNoShow(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Mark as No-Show</a></li>";
    var MenuItemCheckIn = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_CheckIn(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>CheckIn</a></li>";
    var MenuItemNonArrival = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_NonArrival(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Non Arrival</a></li>";
    var MenuItemCancel = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_Cancel(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Cancel</a></li>";
    var MenuItemMooveRoom = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_MooveRoom(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Moove Room</a></li>";
    var MenuItemQuickPost = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_QuickPost(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Quick Post</a></li>";
    var MenuItemRoomCharge = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_RoomCharge(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Room Charge</a></li>";
    var MenuItemPayment = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_Payment(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Payment</a></li>";
    var MenuItemExtendReservation = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_ExtendReservation(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Extend Reservation</a></li>";
    var MenuItemOpenFolio = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_OpenFolio(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Open Folio</a></li>";
    var MenuItemPrintFolio = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_PrintFolio(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>Print Folio</a></li>";
    var MenuItemCheckOut = "<li><a href='javascript:;' data-folio-balance='FolioBalance' data-room-no='RoomNo' data-member-name='MemberName' data-reservation-no='ReservationNo' data-reservation-updatelog='UpdateLog' onclick=RoomAvailability_CheckOut(this,'ReservationID','MemberFolioID','MemberID','CheckInDate','CheckOutDate','RoomID');>CheckOut</a></li>";

    $("#tblRoomAvailabilityContainer").append('<table id="tblRoomAvailability" class="table table-dashboard dt-responsive nowrap roomavailability-table"><thead></thead><tbody></tbody></table>');
    $("#tblRoomAvailability thead").empty();
    $("#tblRoomAvailability tbody").empty();
    var thead = "<th>Wing</th><th>Floor</th><th>Room Type</th><th>Room#</th>";

    for (var k in data[0]) {
        if (k.toUpperCase() != "ROOMTYPEID" && k.toUpperCase() != "ROOMID" && k.toUpperCase() != "ROOMTYPENAME" && k.toUpperCase() != "ROOMNO" && k.toUpperCase() != "WINGNAME" && k.toUpperCase() != "FLOORNO") {
            thead += "<th class='text-align-center'>" + k.split(",")[1].split("-")[2] + "<br/>" + k.split(",")[0].substr(0, 3) + "</th>"
        }
    }
    $("#tblRoomAvailability thead").append("<tr>" + thead + "</tr>");

    var tbody = "";
    var RID = [];
    var ResIDTaken = "";
    debugger

    for (key in data) {
        tbody += "<tr>";
        tbody += "<td>" + data[key].WingName + "</td><td>" + data[key].FloorNo + "</td><td>" + data[key].RoomTypeName + "</td><td>" + data[key].RoomNo + "</td>";
        for (var k in data[key]) {
            if (k.toUpperCase() != "ROOMTYPEID" && k.toUpperCase() != "ROOMID" && k.toUpperCase() != "ROOMTYPENAME" && k.toUpperCase() != "ROOMNO" && k.toUpperCase() != "WINGNAME" && k.toUpperCase() != "FLOORNO") {
                if (data[key][k] != "") {
                    var subData = JSON.parse(data[key][k]);
                    var MenuItem = "";
                    if (subData.ReservationStatus_Term.toUpperCase() != "CHECKOUT") {
                        if (subData.ReservationStatus_Term.toUpperCase() != "BLOCK" && subData.ReservationStatus_Term.toUpperCase() != "NOTICE") {
                            var status = null;
                            if (ResIDTaken.indexOf(data[key].RoomID + "_" + subData.ReservationID) < 0) {
                                RID.push(data[key].RoomID + "_" + subData.ReservationID);
                                ResIDTaken += "#" + data[key].RoomID + "_" + subData.ReservationID + "#"
                            }
                            MenuItem += "<div style='width:100%;height:100%' class='custome-dropdown-action' onclick=OpenCustomeDropdownMenu(event,this,'" + data[key].RoomID + "_" + subData.ReservationID + "');>" + subData.MemberName + " : " + subData.ReservationNo + "</div>";
                            MenuItem += "<div class='dropdown-menu action-dropdown custome-dropdown-menu " + data[key].RoomID + "_" + subData.ReservationID + "'>";
                            MenuItem += "<ul>";

                            var CheckInDate = $.fn.datepicker.DPGlobal.formatDate(new Date(subData.CheckInDate), getDateFormat(), "en");
                            var CheckOutDate = $.fn.datepicker.DPGlobal.formatDate(new Date(subData.CheckOutDate), getDateFormat(), "en");

                            if (subData.ReservationStatus_Term.toUpperCase() == "CONFIRMED") {
                                if (CheckInDate === TodayDate) {
                                    MenuItem += MenuItemNoShow;
                                }
                                if (CheckInDate === TodayDate) {
                                    MenuItem += MenuItemNonArrival;
                                }
                                MenuItem += MenuItemCheckIn;
                                MenuItem += MenuItemCancel;
                            }
                            else if (subData.ReservationStatus_Term.toUpperCase() == "NO SHOW") {
                                MenuItem += MenuItemCheckIn;
                                MenuItem += MenuItemCancel;
                            }
                            else if (subData.ReservationStatus_Term.toUpperCase() == "NON ARRIVAL") {
                                MenuItem += MenuItemCheckIn;
                                MenuItem += MenuItemCancel;
                            }
                            else if (subData.ReservationStatus_Term.toUpperCase() == "CHECKIN") {
                                MenuItem += MenuItemMooveRoom;
                                MenuItem += MenuItemQuickPost;
                                MenuItem += MenuItemRoomCharge;
                                MenuItem += MenuItemPayment;
                                MenuItem += MenuItemExtendReservation;
                                MenuItem += MenuItemOpenFolio;
                                MenuItem += MenuItemPrintFolio;
                                MenuItem += MenuItemCheckOut;
                            }
                            else if (subData.ReservationStatus_Term.toUpperCase() == "IN HOUSE") {
                                MenuItem += MenuItemCheckIn;
                            }
                            MenuItem = MenuItem.replaceAll("ReservationID", subData.ReservationID).replaceAll("MemberFolioID", subData.MemberFolioID).replaceAll("MemberID", subData.MemberID).replaceAll("CheckInDate", CheckInDate).replaceAll("CheckOutDate", CheckOutDate).replaceAll("ReservationNo", subData.ReservationNo.replaceAll(" ", "-")).replaceAll("RoomID", data[key].RoomID).replaceAll("MemberName", subData.MemberName).replaceAll("UpdateLog", subData.UpdateLog).replaceAll("RoomNo", data[key].RoomNo).replaceAll("FolioBalance", subData.Balance);  //
                            MenuItem += "</ul>";
                            MenuItem += "</div>";
                            tbody += "<td data-toggle='tooltip' data-html='true' title='Guest : " + subData.MemberName + "<br/>Res# : " + subData.ReservationNo + "<br/>Status : " + subData.ReservationStatus_Term + "<br/>Arrival : " + CheckInDate + "<br/>Departure : " + CheckOutDate + "'   class='staus-bg-color-" + subData.ReservationStatus_Term.replace(" ", "").toLowerCase() + "' data-rr='" + data[key].RoomID + "_" + subData.ReservationID + "' data-r='" + subData.ReservationID + "' data-mf='" + subData.MemberFolioID + "'>" + MenuItem + "</td>";
                        }
                        else if (subData.ReservationStatus_Term.toUpperCase() == "NOTICE") {
                            if (ResIDTaken.indexOf(data[key].RoomID + "_" + subData.NoticeID) < 0) {
                                RID.push(data[key].RoomID + "_" + subData.NoticeID);
                                ResIDTaken += "#" + data[key].RoomID + "_" + subData.NoticeID + "#"
                            }
                            var CheckInDate = $.fn.datepicker.DPGlobal.formatDate(new Date(subData.StartDate), getDateFormat(), "en");
                            var CheckOutDate = $.fn.datepicker.DPGlobal.formatDate(new Date(subData.EndDate), getDateFormat(), "en");

                            MenuItem += "<div style='width:100%;height:100%' class='custome-dropdown-action'>" + subData.MemberName + " : " + subData.ReservationNo + "</div>";
                            tbody += "<td data-toggle='tooltip' data-html='true' title='Status : " + subData.ReservationStatus_Term + "<br/>Type :" + subData.Noticetype + "<br/>Reason :" + subData.NoticeReason + "<br/>From : " + CheckInDate + "<br/>To : " + CheckOutDate + "'   class='staus-bg-color-" + subData.ReservationStatus_Term.replace(" ", "").toLowerCase() + "' data-rr='" + data[key].RoomID + "_" + subData.NoticeID + "' data-r='" + subData.NoticeID + "' data-mf='" + subData.NoticeID + "'>" + MenuItem + "</td>";
                        }
                        else if (subData.ReservationStatus_Term.toUpperCase() == "BLOCK") {
                            if (ResIDTaken.indexOf(data[key].RoomID + "_" + subData.BlockRoomID) < 0) {
                                RID.push(data[key].RoomID + "_" + subData.BlockRoomID);
                                ResIDTaken += "#" + data[key].RoomID + "_" + subData.BlockRoomID + "#"
                            }
                            var CheckInDate = $.fn.datepicker.DPGlobal.formatDate(new Date(subData.StartDate), getDateFormat(), "en");
                            var CheckOutDate = $.fn.datepicker.DPGlobal.formatDate(new Date(subData.EndDate), getDateFormat(), "en");

                            MenuItem += "<div style='width:100%;height:100%' class='custome-dropdown-action'>" + subData.ReservationStatus_Term + " : " + subData.BlockReason + "</div>";
                            tbody += "<td data-toggle='tooltip' data-html='true' title='Status : " + subData.ReservationStatus_Term + "<br/>Reason :" + subData.BlockReason + "<br/>From : " + CheckInDate + "<br/>To : " + CheckOutDate + "'   class='staus-bg-color-" + subData.ReservationStatus_Term.replace(" ", "").toLowerCase() + "' data-rr='" + data[key].RoomID + "_" + subData.BlockRoomID + "' data-r='" + subData.BlockRoomID + "' data-mf='" + subData.BlockRoomID + "'>" + MenuItem + "</td>";
                        }
                    }
                    else {
                        tbody += "<td id='' data-r='' data-mf=''></td>";
                    }
                }
                else {
                    tbody += "<td id='' data-r='' data-mf=''></td>";
                }
            }
        }
        tbody += "</tr>";
    }

    $("#tblRoomAvailability tbody").append(tbody);
    $('#tblRoomAvailability').DataTable({
        scrollY: $(".content.d-flex.flex-column.flex-column-fluid").height() - $("#pageHeader").height() - 40,
        scrollX: true,
        scrollCollapse: false,
        paging: false,
        info: false,
        ordering: false,
        searching: false,
        search: false,
        fixedColumns: {
            leftColumns: 4
        },
    });
    for (key in RID) {
        var TotalTdByID = $("td[data-rr='" + RID[key] + "']").length;
        $("td[data-rr='" + RID[key] + "']:first").attr("colspan", TotalTdByID);
        $("td[data-rr='" + RID[key] + "']:gt(0)").remove();
    }
    $("[data-toggle='tooltip']").tooltip();
}

function OpenCustomeDropdownMenu(e, obj, id) {
    e.preventDefault();
    e.stopPropagation();
    $(".custome-dropdown-menu").hide();
    var menuwidth = $(".custome-dropdown-menu." + id).width();
    $(".custome-dropdown-menu." + id).css("top", 10).css("left", e.pageX - $(obj).offset().left).show();
    if ($(".custome-dropdown-menu." + id).offset().left + menuwidth > document.body.getBoundingClientRect().width) {
        $(".custome-dropdown-menu." + id).css("top", 10).css("left", e.pageX - $(obj).offset().left - menuwidth);
    }
}

$(window).click(function () {
    $(".custome-dropdown-menu").hide();
});

function RoomAvailability_MooveRoom(obj, rid, mfid, mid, checkin, checkout, roomid) {
    $("#modalRoomAvailabilityMoveRoom").html("");
    let data = {
        'id': rid,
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

function RoomAvailability_ExtendReservation(obj, rid, mfid, mid, checkin, checkout, roomid) {
    $("#modalRoomAvailabilityExtendReservation").html("");
    let data = {
        'id': rid,
        'data': tokenvalue,
    };
    BindSkeleton('line', $("#tblRoomAvailability_wrapper"));
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/ExtendReservation',
        data: data,
        success: function (data) {
            $("#modalRoomAvailabilityExtendReservation").html(data);
            $("#modalRoomAvailabilityExtendReservation").modal();
            RemoveSkeleton($("#tblRoomAvailability_wrapper"));
        },
        error: function () {
            RemoveSkeleton($("#tblRoomAvailability_wrapper"));
            notify("error", "Error", "Content Load Fail");
        }
    });
}


var RoomAvailability_Payment_rid = "";
var RoomAvailability_Payment_mfid = "";
var RoomAvailability_Payment_mid = "";
var RoomAvailability_Payment_rno = "";

function RoomAvailability_Payment(obj, rid, mfid, mid, checkin, checkout, roomid) {
    RoomAvailability_Payment_rid = rid;
    RoomAvailability_Payment_mfid = mfid;
    RoomAvailability_Payment_mid = mid;
    RoomAvailability_Payment_rno = $(obj).attr("data-reservation-no");

    BindSkeleton('line', $("#tblRoomAvailability_wrapper"));
    let data = {
        'data': tokenvalue,
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/ReservationPayment',
        data: data,
        success: function (data) {
            $("#modalReservationPaymentFromRoomAvailibility .modal-body").html(data);
            $("#modalReservationPaymentFromRoomAvailibility").modal().on('hidden.bs.modal', function () {
                $('#modalReservationPaymentFromRoomAvailibility .modal-body').html('');
            });
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
            fnGetReservationCalculateCheckInPayment({
                ReservationID: rid,
                FolioID: mfid,
                IsForCheckIn: false,
                CheckInDate: checkin
            });
        },
        error: function () {
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });


}


function fnCallSavePaymentFunctionFromRoomAvailabilityBasePageWithPara() {
    if (RoomAvailability_Payment_rid !== "" && RoomAvailability_Payment_mid !== "" && RoomAvailability_Payment_mfid !== "") {
        fnSavePayment(RoomAvailability_Payment_rid, RoomAvailability_Payment_mfid, RoomAvailability_Payment_mid, RoomAvailability_Payment_rno);
    }
}

function RoomAvailability_CheckIn(obj, rid, mfid, mid, checkin, checkout, roomid) {
    $("#modalCheckInReservation").html("");
    let data = {
        'id': rid,
        'data': tokenvalue,
    };
    BindSkeleton('line', $("#tblRoomAvailability_wrapper"));
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckInReservation',
        data: data,
        success: function (data) {
            $("#modalCheckInReservation").html(data);
            $("#modalCheckInReservation").modal().on('hidden.bs.modal', function () {
                $('#modalCheckInReservation').html('');
            });;
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
        },
        error: function () {
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}


function RoomAvailability_OpenFolio(obj, rid, mfid, mid, checkin, checkout, roomid) {
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/ViewFolio?${$.param({ "data": tokenvalue, "folioId": mfid, "reservationId": rid, "folioName": $(obj).attr("data-member-name"), "memberId": mid, "roomId": roomid })}`;
    window.location.href = url;
}

function RoomAvailability_CheckOut(obj, rid, mfid, mid, checkin, checkout, roomid) {
    $("#modalCheckOutReservation").html("");
    let data = {
        'FolioID': mfid,
        'ReservationID': rid,
        'MemberID': mid,
        'data': tokenvalue,
    };
    BindSkeleton('line', $("#tblRoomAvailability_wrapper").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckOutReservation',
        data: data,
        success: function (data) {
            $("#modalCheckOutReservation").html(data);
            $("#modalCheckOutReservation").modal().on('hidden.bs.modal', function () {
                $('#modalCheckOutReservation').html('');
            });
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
        },
        error: function () {
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function RoomAvailability_Cancel(obj, rid, mfid, mid, checkin, checkout, roomid) {
    $("#modalCancelReservation").html("");
    let data = {
        'id': rid,
        'data': tokenvalue,
    };
    BindSkeleton('line', $("#tblRoomAvailability_wrapper").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CancelReservation',
        data: data,
        success: function (data) {
            $("#modalCancelReservation").html(data);
            $("#modalCancelReservation").modal().on('hidden.bs.modal', function () {
                $('#modalCheckOutReservation').html('');
            });
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
        },
        error: function () {
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function RoomAvailability_MakeAsNoShow(obj, rid, mfid, mid, checkin, checkout, roomid) {
    let data = {
        'ReservationID': rid,
        'CompanyID': getEncryptedCompanyID(),
        'PropertyID': gePropertyID(),
        'UpdateLog': $(obj).attr("data-reservation-updatelog"),
        'UserID': getUserID(),
    };
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure you want to make <b> No-Show </b> RES# <b>" + $(obj).attr("data-reservation-no") + "</b>?",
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
            if (rid != null && rid != undefined && rid != "") {
                $.ajax({
                    type: "POST",
                    url: `${getBaseURL()}/Reservation/NoShowReservation`,
                    contentType: "application/json;charset=utf-8",
                    data: JSON.stringify(data),
                    dataType: "json",
                    beforeSend: function () {
                        BindSkeleton('line', $("#tblRoomAvailabilityContainer").parent());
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
                                RemoveSkeleton($("#tblRoomAvailabilityContainer").parent());
                                $('#tblRoomAvailabilityContainer').DataTable().clear().destroy();
                                fnSearch();
                            }
                            else {
                                RemoveSkeleton($("#tblRoomAvailabilityContainer").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#tblRoomAvailabilityContainer").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function RoomAvailability_NonArrival(obj, rid, mfid, mid, checkin, checkout, roomid) {
    let data = {
        'ReservationID': rid,
        'CompanyID': getEncryptedCompanyID(),
        'PropertyID': gePropertyID(),
        'UpdateLog': $(obj).attr("data-reservation-updatelog"),
        'UserID': getUserID(),
    };
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure you want to make <b> Non-Arrival </b> RES# <b>" + $(obj).attr("data-reservation-no") + "</b>?",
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
            if (rid != null && rid != undefined && rid != "") {
                $.ajax({
                    type: "POST",
                    url: `${getBaseURL()}/Reservation/NonArrivalReservation`,
                    contentType: "application/json;charset=utf-8",
                    data: JSON.stringify(data),
                    dataType: "json",
                    beforeSend: function () {
                        BindSkeleton('line', $("#tblRoomAvailabilityContainer").parent());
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
                                RemoveSkeleton($("#tblRoomAvailabilityContainer").parent());
                                $('#tblRoomAvailabilityContainer').DataTable().clear().destroy();
                                fnSearch();
                            }
                            else {
                                RemoveSkeleton($("#tblRoomAvailabilityContainer").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#tblRoomAvailabilityContainer").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function RoomAvailability_PrintFolio(obj, rid, mfid, mid, checkin, checkout, roomid) {
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/PrintFolioStatement?${$.param({ "folioId": mfid, "reservationId": rid, "startDate": checkin, "endDate": checkout })}`;

    window.open(url, '_blank');
}

function RoomAvailability_QuickPost(obj, rid, mfid, mid, checkin, checkout, roomid) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'folioid': mfid,
        'reservationID': rid,
        'memberId': mid,
        'roomNo': $(obj).attr("data-room-no"),
        'folioNo': $(obj).attr("data-reservation-no"),
        'name': $(obj).attr("data-member-name"),
        'balance': $(obj).attr("data-folio-balance")
    };
    BindSkeleton('line', $("#tblRoomAvailability_wrapper").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Quickpost/Quickpost',
        data: data,
        success: function (data) {
            $('#modalQuickPost').html(data);
            $('#modalQuickPost').modal();
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
        }
    });
}

function redirectToList() {
    /*fnSearch();*/
}

function RoomAvailability_RoomCharge(obj, rid, mfid, mid, checkin, checkout, roomid) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    BindSkeleton('line', $("#tblRoomAvailability_wrapper").parent());

    $.ajax({
        type: "POST",
        url: `/frontdesk/folio/PostAccommodationCharge?${$.param({ "token": tokenvalue, "folioId": mfid, "reservationId": rid, "roomId": roomid, "startDate": checkin, "endDate": checkout, "counterId": getCounterID() })}`,
        success: function (data) {
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
            $('#modalRoomCharges').html(data);
            $('#modalRoomCharges').modal();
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
            RemoveSkeleton($("#tblRoomAvailability_wrapper").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closePostAccomodationModal() {
    $('#modalRoomCharges').html('');
    $("#modalRoomCharges").modal('hide');
}


function fnGetRoomType() {
    $("#ddlRoomNo").empty();
    $("#ddlRoomNo").append("<option value=''>Room No</option>");
    if ($("#ddlRoomType").val() !== "" && $("#ddlRoomType").val() !== "") {
        //let RoomTypeID = $("#BlockRoom_RoomTypeID").val();

        let input = {
            CompanyID: getCompanyID(),
            PropertyID: gePropertyID(),
            RoomTypeID: $("#ddlRoomType").val(),
            PageNum: 1,
            PageSize: 1000
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: `${getBaseURL()}/Room/GetRoomListDDL`,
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
                            $("#ddlRoomNo").append("<option value='" + data.data[key].roomID + "'>" + data.data[key].roomNo + "</option>");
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