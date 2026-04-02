const baseURL = getBaseURL();
const tokenvalue = getToken();
let url = `${baseURL}/Reservation/GetReservationList`;

$("#aAddNewReservation").attr("href", $("#aAddNewReservation").attr("href") + "?data=" + tokenvalue);

$('.datetimepicker').datetimepicker({
    format: getDateFormat(),
    todayHighlight: true,
    weekStart: 0,
    autoclose: true,
    multidate: false,
    minView: 2,
    pickTime: false,
});

$("#txtCheckInDate").datetimepicker("update", new Date());
//$("#txtCheckOutDate").datetimepicker("update", new Date());


function fnAdvSearch() {
    $(".advserach").toggle();
}

function fnClearSearch() {
    $("#txtMemberName").val("");
    $("#txtReservationNo").val("");
    $("#ddlStatus").val("");
    $("#txtCheckInDate").datetimepicker("update", new Date());
    //$("#txtCheckOutDate").datetimepicker("update", new Date());
    $("#ddlAgent").val("");
    $("#txtRoomNo").val("");
    $("#ddlRoomType").val("");
    fnSearch();
}

function fnSearch() {
    $(".advserach").hide();
    let data = {
        MemberName: $("#txtMemberName").val(),
        ReservationNo: $("#txtReservationNo").val(),
        ReservationStatus_Term: $("#ddlStatus").val(),
        CheckInDate: $("#txtCheckInDate").val(),
        CheckOutDate: $("#txtCheckOutDate").val(),
        CorporateID: $("#ddlAgent").val(),
        RoomNo: $("#txtRoomNo").val(),
        RoomTypeID: $("#ddlRoomType").val(),
        DiscountID: $("#ddlDiscount").val(),
        RateCardID: $("#ddlRateCard").val()
    };

    var reservationTable = $("#reservationListTable").DataTable({
        "pageLength": 100,
        "processing": false,
        //"language": {
        //    "processing": "<div class='skeleton-post'><div class='skeleton-line'></div><div class='skeleton-line'></div><div class='skeleton-line'></div><div class='skeleton-line'></div></div>"
        //},
        "serverSide": true,
        "orderMulti": false,
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        //"dom": "rtip",
        "order": [[1, "desc"]],
        "bFilter": false,
        "dom": "Blfrtip",
        "lengthChange": false,
        "buttons": [
            {
                extend: 'copy',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]
                }
            },
            {
                extend: 'csv',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [1, 2, 3, 4,5,6,7,8,9,10]
                }
            },
            {
                extend: 'excel',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]
                }
            },
            {
                extend: 'pdf',
                className: "buttonsToHide",
                footer: true,
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]
                },
                orientation: 'landscape'
            },
            {
                extend: 'print',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]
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
                BindSkeleton('line', $("#reservationListTable").parent());
                $("#reservationListTable").parent().addClass("min-height-for-table-with-actionmenu");
            },
            "error": function () {
                $("#reservationListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#reservationListTable").parent());
            },
            "dataFilter": function (data) {
                $("#reservationListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#reservationListTable").parent());
                data = jQuery.parseJSON(data);
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                var TotalRecords = 0;
                var IsExport = data.data.exportRole;

                if (IsExport == false) {
                    reservationTable.buttons('.buttonsToHide').nodes().addClass('hide');
                }
                else {
                    reservationTable.buttons('.buttonsToHide').nodes().removeClass('hide');
                }

                if (data.data.list.length > 0) {
                    TotalRecords = data.data.list[0].TotalRecords;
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
            {
                "data": "ReservationStatus_Term", "name": "ReservationStatus_Term",
                "render": function (data) {
                    return '<label class="status-label-alignment status-bg-img-' + data.replace(" ", "") + '" title="' + data + '"></label>';
                }
            },
            { "data": "ReservationNo", "name": "ReservationNo" },
            { "data": "MemberName", "name": "MemberName" },
            { "data": "RoomNo", "name": "RoomNo" },
            { "data": "RoomTypeName", "name": "RoomTypeName" },
            {
                "data": "CheckInDate", "name": "CheckInDate",
                "render": function (data, type, row, meta) {
                    return $.fn.datepicker.DPGlobal.formatDate(new Date(data.split("T")[0]), getDateFormat(), "en") + " - " + $.fn.datepicker.DPGlobal.formatDate(new Date(row.CheckOutDate.split("T")[0]), getDateFormat(), "en");
                }
            },
            {
                "data": "NoOfStay", "name": "NoOfStay",
                "render": function (data, type, row, meta) {
                    return data + " (" + row.StayType_Term.substr(0, 1) + ")";
                }
            },
            {
                "data": "Payment", "name": "Payment", "render": function (data, type, row, meta) {
                    return data.toFixed(2);
                }
            },
            { "data": "DiscountName", "name": "DiscountName" },
            { "data": "RateName", "name": "RateName" },
            {
                "data": "FolioBalance", "name": "FolioBalance", "render": function (data, type, row, meta) {
                    return data.toFixed(2);
                }
            },
            //{ "data": "LDY", "name": "LDY" },
            //{ "data": "MSG", "name": "MSG" },
            {
                "data": "ReservationID", "name": "ReservationID", "render": function (data, type, row, meta) {
                    var CheckInDate = new Date(row.CheckInDate.split("T")[0]);
                    var TodayDate = new Date();

                    var TodayIsCheckInDate = false;
                    if (CheckInDate.getFullYear() === TodayDate.getFullYear() && CheckInDate.getMonth() === TodayDate.getMonth() && CheckInDate.getDate() === TodayDate.getDate()) {
                        TodayIsCheckInDate = true;
                    }

                    var Action = '<div class="dropdown dropleft show">';
                    Action += '<a class="btn action-dropdown-btn p-0" href="javascript:;" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                    Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                    Action += '</a>';
                    Action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                    Action += '<ul>';
                    Action += '<li><a href="/frontdesk/Reservation/Details?id=' + data + '&data=' + tokenvalue + '">Edit</a></li>';
                    Action += '</ul>';
                    Action += '<ul>';

                    if (CheckInDate.getFullYear() === TodayDate.getFullYear() && CheckInDate.getMonth() === TodayDate.getMonth() && CheckInDate.getDate() === TodayDate.getDate()) {
                        Action += '<li><a href="javascript:;" onclick=fnNoShowReservation1("' + row.ReservationID + '","' + row.UpdateLog + '","' + row.ReservationNo + '")>Mark as No-Show</a></li>';
                    }
                    if (CheckInDate.getFullYear() === TodayDate.getFullYear() && CheckInDate.getMonth() === TodayDate.getMonth() && CheckInDate.getDate() === TodayDate.getDate()) {
                        Action += '<li><a href="javascript:;" onclick=fnNonArrivalReservation("' + row.ReservationID + '","' + row.UpdateLog + '","' + row.ReservationNo + '")>Mark as Non-Arrival</a></li>';
                    }
                    if (row.ReservationStatus_Term.toUpperCase() === "UNCONFIRMED" || row.ReservationStatus_Term.toUpperCase() === "CONFIRMED" || row.ReservationStatus_Term.toUpperCase() === "NO SHOW" || row.ReservationStatus_Term.toUpperCase() === "NON ARRIVAL") {
                        Action += '<li><a onclick=fnCancelReservation("' + data + '") href="javascript:;">Cancel Reservation</a></li>';
                    }
                    else {
                        Action += '<li><a onclick=fnCancelReservationAreNotValid("' + data + '") href="javascript:;">Cancel Reservation</a></li>';
                    }
                    Action += '</ul>';
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;"onclick=fnOpenmodalReservationDeposit("' + row.ReservationID + '","' + row.RoomTypeID + '")>Deposite</a></li>';
                    Action += '</ul>';
                    Action += '<ul>';
                    if (row.ReservationStatus_Term.toUpperCase() == "CONFIRMED") {
                        Action += '<li><a href="javascript:;" onclick=fnOpenmodalAdvacedPayment("' + row.MemberFolioID + '","' + row.ReservationID + '","' + row.MemberID + '","' + row.CheckInDate + '","' + row.ReservationNo+'")>Advance Payment</a></li>';
                    }
                    if (row.ReservationStatus_Term.toUpperCase() !== "CHECKIN" && row.ReservationStatus_Term.toUpperCase() !== "CHECKOUT" && row.ReservationStatus_Term.toUpperCase() !== "CANCELLED" && TodayIsCheckInDate) {
                        Action += '<li><a href="javascript:;" onclick=fnCheckInReservation("' + data + '")>Check In</a></li>';
                    }
                    else {
                        Action += '<li><a href="javascript:;" onclick=fnCheckInDateAreNotValid() class="disabled">Check In</a></li>';
                    }
                    if (row.ReservationStatus_Term.toUpperCase() === "CHECKIN") {
                        Action += '<li><a href="javascript:;" onclick=fnCheckOutReservation("' + row.MemberFolioID + '","' + data + '","' + row.MemberID + '")>Check Out</a></li>';
                    }
                    else {
                        Action += '<li><a href="javascript:;" onclick=fnCheckOutAreNotValid() class="disabled">Check Out</a></li>';
                    }
                    Action += '<li><a href="javascript:;" onclick="sendConformationEmail(\'' + row.ReservationID + '\')">Send Confirmation Letter</a></li>';
                    Action += '</ul>';
                    Action += '</div>';
                    Action += '</div>';
                    return Action;
                }
            }
        ],
        'columnDefs': [
            {
                'targets': [11],
                'orderable': false,
                "className": "text-align-center",
            },
            {
                'targets': [7],
                'orderable': false,
                "className": "text-align-right",
            },
            {
                'targets': [8],
                "className": "text-align-right",
            },
            {
                'targets': [9],
                'orderable': false,
                "className": "text-align-center",
            },
            {
                'targets': [10],
                'orderable': false,
                "className": "text-align-center",
            },
            {
                'targets': [3],
                "className": "fw-boldest",
            }
        ]

    });
}

fnSearch();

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
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
    $.ajax({
        type: "POST",
        data: JSON.stringify({
            CompanyID: getEncryptedCompanyID(),
            PropertyID: gePropertyID(),
            PageNum: 1,
            PageSize: 9999
        }),
        url: `${baseURL}/Discount/GetDiscountList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
          
            for (key in data.data) {
                $("#ddlDiscount").append("<option value='" + data.data[key].discountID + "'>" + data.data[key].discountName + "</option>");
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
    $.ajax({
        type: "POST",
        data: JSON.stringify({
            CompanyID: getEncryptedCompanyID(),
            PropertyID: gePropertyID(),
            PageNum: 1,
            PageSize: 9999
        }),
        url: `${baseURL}/RateCard/GetRateCardList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            for (key in data.data) {
                $("#ddlRateCard").append("<option value='" + data.data[key].rateID + "'>" + data.data[key].rateName + "</option>");
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

BindPageAllDll();

function fnCheckInReservation(id) {
    $("#modalCheckInReservation").html("");
    let data = {
        'id': id,
        'data': tokenvalue,
    };
    BindSkeleton('line', $("#reservationListTable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CheckInReservation',
        data: data,
        success: function (data) {
            $("#modalCheckInReservation").html(data);
            $("#modalCheckInReservation").modal();
            RemoveSkeleton($("#reservationListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#reservationListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnCancelReservationAreNotValid() {
    notify("error", "Error", 'Cancellation date is not valid or already cancel');
}

function fnCheckInDateAreNotValid() {
    notify("error", "Error", 'Arrival date is not valid or already checkin');
}

function fnCheckOutReservation(FolioID, ReservationID, MemberID) {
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

function fnCheckOutAreNotValid() {
    notify("error", "Error", 'Invalid checkout opration');
}

function fnCancelReservation(id) {
    $("#modalCancelReservation").html("");
    let data = {
        'id': id,
        'data': tokenvalue,
    };
    BindSkeleton('line', $("#reservationListTable").parent());
    $.ajax({
        type: "POST",
        url: '/frontdesk/Reservation/CancelReservation',
        data: data,
        success: function (data) {
            $("#modalCancelReservation").html(data);
            $("#modalCancelReservation").modal();
            RemoveSkeleton($("#reservationListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#reservationListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function fnNoShowReservation1(ReservationID, UpdateLog, ReservationNo) {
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
                        BindSkeleton('line', $("#reservationListTable").parent());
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
                                RemoveSkeleton($("#reservationListTable").parent());
                                $('#reservationListTable').DataTable().clear().destroy();
                                fnSearch();
                            }
                            else {
                                RemoveSkeleton($("#reservationListTable").parent());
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
                        BindSkeleton('line', $("#reservationListTable").parent());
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
                                RemoveSkeleton($("#reservationListTable").parent());
                                $('#reservationListTable').DataTable().clear().destroy();
                                fnSearch();
                            }
                            else {
                                RemoveSkeleton($("#reservationListTable").parent());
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

function sendConformationEmail(ReservationID) {
    $.ajax({
        type: "GET",
        url: `${baseURL}/Reservation/SendConformationLetter?${$.param({ "reservationId": ReservationID })}`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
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
                //    APIName: `${baseURL}/Floor/GetFloorList`,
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

function fnOpenmodalAdvacedPayment(FolioID, ReservationID, MemberID,CheckinDate,ReservationNo) {
    if (getCounterID() == '' || getCounterID() == null) {
        notify("error", "Error", "Please Login With Counter");
        return false;
    }
    $("#reservationList_reservationId").val(ReservationID);
    $("#reservationList_folioId").val(FolioID);
    $("#reservationList_memberId").val(MemberID);
    $("#reservationList_reservationNo").val(ReservationNo);

    if (ReservationID !== "" && FolioID !== "" && CheckinDate !== "") {
        fnGetReservationCalculateCheckInPayment({
            ReservationID: ReservationID,
            FolioID: FolioID,
            IsForCheckIn: true,
            CheckInDate: CheckinDate
        });
        $("#modalReservationAdvancedPayment").modal();
    }
}
function fnCallSaveAdvancedPaymentFunction() {
    if ($("#reservationList_reservationId").val() !== "" && $("#reservationList_memberId").val() !== "" && $("#reservationList_folioId").val() !== "") {
        fnSavePayment($("#reservationList_reservationId").val(), $("#reservationList_folioId").val(), $("#reservationList_memberId").val(), $("#reservationList_reservationNo").val());
    }
}

function fnOpenmodalReservationDeposit(ReservationID, RoomTypeID) {
    let input = {
        CompanyID: "",
        PropertyID: "",
        RoomTypeID: RoomTypeID,
        PageNum: 1,
        PageSize: 1500
    };
    BindAllDepositList(input);
    $("#modalReservationDeposit").modal();
    fnGetReservationDepositList({
        CompanyID: "",
        PropertyID: "",
        ReservationID: ReservationID,
        MemberID: "",
        FolioID: "",
        TransactionType_Term: "Deposit Received"
    });
}
function fnCallSaveDepositFunctionFromBasePageWithPara() {
    if ($("#Reservation_ReservationID").val() !== "" && $("#Reservation_MemberID").val() !== "" && $("#Reservation_MemberFolioID").val() !== "") {
        fnSaveDeposit($("#Reservation_ReservationID").val(), $("#Reservation_MemberFolioID").val(), $("#Reservation_MemberID").val(), $("#Reservation_ReservationNo").val());
    }
}