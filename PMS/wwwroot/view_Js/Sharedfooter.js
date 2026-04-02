var enddate1 = new Date(new Date().getFullYear(), new Date().getMonth() + 1, new Date().getDate()).toISOString().substring(0, 10);

let dateFormat = getDateFormat();
let dpg = $.fn.datepicker.DPGlobal;
var startdate = dpg.formatDate(new Date(), dateFormat, "en");
var enddate = dpg.formatDate(new Date(enddate1), dateFormat, "en");

$(document).ready(function () {
    $('#Status-box').click(function (e) {
        ToDaysStatusList();
        e.preventDefault();
        e.stopPropagation();
        $(".footer-menu-popup").hide(100);
        $('#Status-popup-box').toggle(100);

        $('#room-box').hide(100);
        $('#arrival-departure-popup').hide(100);

    });
    $('#Status-popup-box').click(function (e) {
        e.stopPropagation();
    });
    $('body').click(function () {
        $('#Status-popup-box').hide(100);
    });

    $('#Room-to-sell-box').click(function (e) {
        e.preventDefault();
        ReservationStatusSummeryList();
        e.stopPropagation();
        RoomToSellListFooter();
        $(".footer-menu-popup").hide(100);
        $('#room-box').toggle(100);

        $('#Status-popup-box').hide(100);
        $('#arrival-departure-popup').hide(100);
    });
    $('#room-box').click(function (e) {
        e.stopPropagation();
    });
    $('body').click(function () {
        $('#room-box').hide(100);
    });

    
    $('.datepicker').datepicker({
        format: getDateFormat(),
        todayHighlight: true,
        weekStart: 0,
        autoclose: true,
        multidate: false,
    });
   
});

function ToDaysStatusList() {
    let data = {
        'companyID': getCompanyID(),
        'propertyID': gePropertyID(),
        'toDaysDate': new Date(),
    }
    $.ajax({
        type: "POST",
        url: '/frontdesk/Dashboard/Statuspopupbox',
        //contentType: "application/json;charset=utf-8",
        data: data,
        datatype: "html",
        success: function (data) {
            $("#Status-popup-box").html("");
            $("#Status-popup-box").append(data);
            //alert("success");
            //hideLoader();
        },
        error: function (err) {
            notify("error", "Error", "Content Load Fail");
            //hideLoader();
        }
    });

}

function ToDaysStatusList() {
    BindSkeleton('line', $("#todaybox").parent());
    let data = {
        'companyID': getCompanyID(),
        'propertyID': gePropertyID(),
        'toDaysDate': new Date().toISOString(),
    }
    $.ajax({
        type: "POST",
        url: '/frontdesk/Dashboard/Statuspopupbox',
        //contentType: "application/json;charset=utf-8",
        data: data,
        datatype: "html",
        success: function (data) {
            RemoveSkeleton($("#todaybox").parent());
            $("#Status-popup-box").html("");
            $("#Status-popup-box").append(data);
            //alert("success");
            //hideLoader();
        },
        error: function (err) {
            notify("error", "Error", "Content Load Fail");
            //hideLoader();
        }
    });

}



function RoomToSellListFooter() {
    BindSkeleton('line', $("#roomToSellTable_Data").parent());

    $("#Arrivaldates").val(startdate);
    $("#Departuredates").val(enddate);

    let data = {
        CompanyID: getCompanyID(),
        PropertyID: gePropertyID(),
        CheckInDate: startdate,
        CheckOutDate: enddate,
        RoomTypeID: '',
        IsForTotal: false,
        ReservationIDs: '',
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Widget/GetReservationRoomToSellList`,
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
                $('#roomToSellTable_Data').DataTable().clear().destroy();
                RemoveSkeleton($("#roomToSellTable_Data").parent());
                var arrrialTableLine = 7;
                var dataArray = [];
                if (data != null && data.data.length > 0) {
                    for (key in data.data) {

                        arrrialTableLine = arrrialTableLine - 1;

                        dataArray.push({ "roomTypeName": data.data[key].roomTypeName, "vacant": data.data[key].vacant, "occupied": data.data[key].occupied, "beds": data.data[key].beds });
                    }
                }
                else {
                    RemoveSkeleton($("#roomToSellTable_Data").parent());
                }
                if (arrrialTableLine > 0) {
                    for (var i = 0; i < arrrialTableLine; i++) {
                        dataArray.push({
                            "roomTypeName": "", "vacant": "", "occupied": "", "beds": ""
                        });
                    }
                }

                $('#roomToSellTable_Data').DataTable({
                    data: dataArray,
                    paging: false,
                    searching: false,
                    ordering: false,
                    info: false,
                    columns: [
                        { "data": "roomTypeName" },
                        { "data": "vacant" },
                        { "data": "occupied" },
                        { "data": "beds" },

                    ],
                    order: [[1, 'asc']],
                    columnDefs: [
                        { orderable: false, targets: 0 },
                        { orderable: false, targets: -1 }
                    ],
                    retrieve: true,
                });

                $("#roomToSellTable_Data #roomType").removeClass("sorting_asc sorting_disabled");
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#roomToSellTable").parent());
        }
    });
}

function Refreshdate() {
    startdate = $("#Arrivaldates").val();
    enddate = $("#Departuredates").val();
    RoomToSellListFooter();
}

function ReservationStatusSummeryList() {
    BindSkeleton('line', $("#todaybox").parent());
    let data = {
        CompanyID: getCompanyID(),
        PropertyID: gePropertyID(),
        CheckInDate: startdate,
        CheckOutDate: enddate,
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Widget/GetReservationStatusList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.success) {
                if (data != null && data.data.length > 0) {
                    for (key in data.data) {

                        if (data.data[key].TermName == 'UnConfirmed') {
                            $("#unconfirmed").text(data.data[key].Count)
                        }
                        if (data.data[key].TermName == 'CheckIn') {
                            $("#checkIn").text(data.data[key].Count)
                        }
                        if (data.data[key].TermName == 'In House') {
                            $("#inHouse").text(data.data[key].Count)
                        }
                        if (data.data[key].TermName == 'Non Arrival') {
                            $("#nonarrival").text(data.data[key].Count)
                        }
                        if (data.data[key].TermName == 'No Show') {
                            $("#noshow").text(data.data[key].Count)
                        }

                        if (data.data[key].TermName == 'Cancelled') {
                            $("#cancelled").text(data.data[key].Count)
                        }
                        if (data.data[key].TermName == 'Confirmed') {
                            $("#confirmed").text(data.data[key].Count)
                        }
                        if (data.data[key].TermName == 'Waiting') {
                            $("#waitingList").text(data.data[key].Count)
                        }
                        
                    }
                }

            }
        },
        error: function (err) {
            notify("error", "Error", "Content Load Fail");
            //hideLoader();
        }
    });

}
