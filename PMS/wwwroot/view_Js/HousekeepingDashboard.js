$(window).on('load', function () {
    var todayDate = $.fn.datepicker.DPGlobal.formatDate(new Date(), getDateFormat(), "en")
    var enddate1 = new Date(new Date().getFullYear(), new Date().getMonth() + 1, new Date().getDate()).toISOString().substring(0, 10);
    let dateFormat = getDateFormat();
    let dpg = $.fn.datepicker.DPGlobal;
    var enddate = dpg.formatDate(new Date(enddate1), dateFormat, "en");
    ArrivalList(todayDate, enddate);
    DepartureList(todayDate);
    GetTicketList();
});


function ArrivalList(date, enddate) {
    BindSkeleton('line', $("#housekeepingArrivalListTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ToDaysDate: date,
        EndDate: enddate
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/HkpWidget/GetHkpArrivalList`,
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
                RemoveSkeleton($("#housekeepingArrivalListTable").parent());
                var arrivalTableLine = 10;
                var dataArray = [];
                if (data != null && data.data.length > 0) {
                    for (key in data.data) {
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

                        arrivalTableLine = arrivalTableLine - 1;

                        dataArray.push({ "ReservationNo": data.data[key].reservationNo, "MemberName": data.data[key].memberName, "RoomNo": data.data[key].roomNo, "Status": Status });
                    }
                }
                else {
                    RemoveSkeleton($("#housekeepingArrivalListTable").parent());
                }
                if (arrivalTableLine > 0) {
                    for (var i = 0; i < arrivalTableLine; i++) {
                        dataArray.push({ "ReservationNo": "", "MemberName": "", "RoomNo": "", "Status": "" });
                    }
                }
                $("#housekeepingArrivalListTable").DataTable({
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
                            "className": "table-color-text text-align-center"
                        },
                    ],
                    retrieve: true
                });
            }
            else {
                RemoveSkeleton($("#housekeepingArrivalListTable").parent());
                notify("error", "Error", data.message);
            }
        },
        error: function (response) {
            notify("error", "Error", response.responseText);
            //RemoveSkeleton($("#housekeepingArrivalListTable").parent());
        }
    });
}


function DepartureList(date) {
    BindSkeleton('line', $("#housekeepingDepartureListTable").parent());

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ToDaysDate: date
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/HkpWidget/GetHkpDepartureList`,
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
                RemoveSkeleton($("#housekeepingDepartureListTable").parent());
                var departureTableLine = 10;
                var dataArray = [];
                if (data != null && data.data.length > 0) {
                    for (key in data.data) {

                        departureTableLine = departureTableLine - 1;

                        dataArray.push({ "ReservationNo": data.data[key].ReservationNo, "MemberName": data.data[key].MemberName, "RoomNo": data.data[key].RoomNo, "Payment": data.data[key].FolioBalance == null ? data.data[key].FolioBalance : data.data[key].FolioBalance.toFixed(2) });
                    }
                }
                else {
                    RemoveSkeleton($("#housekeepingDepartureListTable").parent());
                }
                if (departureTableLine > 0) {
                    for (var i = 0; i < departureTableLine; i++) {
                        dataArray.push({ "ReservationNo": "", "MemberName": "", "RoomNo": "", "Payment": "" });
                    }
                }

                $("#housekeepingDepartureListTable").DataTable({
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
                            "data": "Payment",
                            "className": "text-align-right"
                        }
                    ],
                    retrieve: true,
                });
            }
            else {
                RemoveSkeleton($("#housekeepingDepartureListTable").parent());
                notify("error", "Error", data.message);
            }

        },
        error: function (err) {
            notify("error", "Error", err.responseText);
            //RemoveSkeleton($("#housekeepingDepartureListTable").parent());
        }
    });
}
