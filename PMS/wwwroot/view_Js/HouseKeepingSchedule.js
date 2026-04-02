const baseURL = getBaseURL();
const tokenvalue = getToken();



let dateFormat = getDateFormat();
let dpg = $.fn.datepicker.DPGlobal;
var startdate = dpg.formatDate(new Date(), dateFormat, "en");
//var enddate = dpg.formatDate(new Date(enddate1), dateFormat, "en");
var enddate = dpg.formatDate(new Date(new Date().setDate(new Date().getDate() + 1)), dateFormat, "en");



$(document).ready(function () {
    HousekeepingList();

    $('.datepicker').datepicker({
        format: getDateFormat(),
        todayHighlight: true,
        weekStart: 0,
        autoclose: true,
        multidate: false,
        minView: 2,
        pickTime: false,
    });
});



function chnageWing(SeleteWind) {
    if (SeleteWind.value != "") {
        let wingid = SeleteWind.value;
        $("#DisplayName").val($("#Manager option:selected").text());

        $('#appendFloor').empty();
        $('#appendFloor').append();

        let data = {
            //HKPSectionID: hkpSectionID,
            CompanyID: getCompanyID(),
            PropertyID: gePropertyID(),
            WingID: wingid,
            PageNum: 1,
            PageSize: 999
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(data),
            url: `${baseURL}/Wing/GetWingFloorList`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            success: function (res) {
                if (res.success) {
                    if (res.data != null && res.data.length > 0) {
                        res.data.forEach(function (ele, ind) {

                            $('#appendFloor').append(
                                `<option value="${ele.floorID}">${ele.floorNo}</option>`);
                        });
                    }
                }
                else {
                    notify("error", "Error", res.message);
                }
                hideLoader();

            },
            error: function (response) {
                notify("error", "Error", response.message);

            }
        });
    }
    else {
        $("#SeleteWind").val("");
    }
}


$('#dropdownHolder select').hide(); //initially dropdown is hidden
$('#selectedAssignedHKP').change(function () { //change click to hidden
    if ($(this).is(':checked')) { //check if checkbox is checked
        $('#dropdownHolder select').show(); //show if checked
    } else {
        $('#dropdownHolder select').hide(); //hide if unchecked
    }
})



function fnClearSearch() {
    $("#txtCheckInDate").val("");
    $("#txtCheckOutDate").val("");
    $("#SeleteWing").val("");
    $("#appendFloor").val("");
    $("#SeleteRoomTypeName").val("");
    $("#SeleteAssignedhousekeeping").val("");
    $('#dropdownHolder select').hide();
    $('#selectedAssignedHKP').prop('checked', false);
    HousekeepingList();
}


function fnSearch() {
    startdate = $("#txtCheckInDate").val();
    //enddate = $("#txtCheckOutDate").val();
   // enddate = startdate;
    var WingId = $("#SeleteWing").val();
    var FloorId = $("#appendFloor").val();
    var RoomTypeId = $("#SeleteRoomTypeName").val();
    var AssignhkpId = $("#SeleteAssignedhousekeeping").val();
    HousekeepingList(WingId, FloorId, RoomTypeId, AssignhkpId);
}


function HousekeepingList(WingId, FloorId, RoomTypeId, AssignhkpId) {
    let data = {
        CompanyID: getCompanyID(),
        PropertyID: gePropertyID(),
        StartDate: startdate,
        EndDate: startdate,
        WingID: WingId,
        FloorID: FloorId,
        RoomTypeID: RoomTypeId,
        HouseKeeperID: AssignhkpId,
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/ManageHousekeeping/GetManageHousekeepingList`,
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

                if (data != null) {

                    var Checkingroomappend = "";
                    var Lockedroomappend = "";
                    var DNDroomappend = "";
                    var Servicedroomappend = "";
                    var InspectedRoomppend = "";
                    var DefaultRoomppend = "";

                    for (key in data.data) {

                        if (data.data[key].HKPStatus_Term == 'CheckIn') {
                            var Action = "";

                            Action += '<div class="dropdown dropleft show">';
                            Action += '<a class="btn action-dropdown-btn p-0" href = "#" role = "button" id = "dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                            Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                            Action += '</a>';
                            Action += '<div class="dropdown-menu action-dropdown dropdown-actionMenu" aria-labelledby="dropdownMenuLink" >';
                            //Action += '<ul>';
                            //Action += '<li><a href="">On Demand</a></li>';
                            // Action += '</ul>';
                            Action += '<ul>';
                            Action += '</ul>';
                            Action += '<ul>';
                            Action += '<li><a href="" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'MarkAsClean\');">Mark As Clean</a></li>';
                            Action += '<li><a href="#"onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'DiscardHKP\');">Discard HKP</a></li>';
                            Action += '</ul>';
                            Action += '<ul>';
                            Action += '<li><a href="#" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'MarkAsLock\');">Mark As Locked</a></li>';
                            Action += '<li><a href="#"onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\' ,\'MarkAsDND\');">Mark As DND</a></li>';
                            Action += '</ul>';
                            Action += '</div>';
                            Action += '</div >';

                            if (data.data[key].CleanType_Term == 'Minimal') {
                                Checkingroomappend += '<div class="menuitem minimal-clean"><span>' + data.data[key].RoomNo + '</span>';
                                // Checkingroomappend += Action;
                                // Checkingroomappend += '</div >';
                            }
                            else if (data.data[key].CleanType_Term == 'Full') {
                                Checkingroomappend += '<div class="menuitem full-clean"><span>' + data.data[key].RoomNo + '</span>';
                                // Checkingroomappend += Action;
                                // Checkingroomappend += '</div >';
                            }
                            else {
                                Checkingroomappend += '<div class="menuitem"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            Checkingroomappend += Action;
                            Checkingroomappend += '</div >';



                        }

                        if (data.data[key].HKPStatus_Term == 'Locked') {
                            var ActionLocked = "";

                            ActionLocked += '<div class="dropdown dropleft show">';
                            ActionLocked += '<a class="btn action-dropdown-btn p-0" href = "#" role = "button" id = "dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                            ActionLocked += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                            ActionLocked += '</a>';
                            ActionLocked += '<div class="dropdown-menu action-dropdown dropdown-actionMenu" aria-labelledby="dropdownMenuLink" >';
                            ActionLocked += '<ul>';
                            ActionLocked += '<li><a href="javascript:" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'Check\');">Check In</a></li>';
                            ActionLocked += '</ul>';
                            ActionLocked += '<ul>';
                            ActionLocked += '<li><a href="" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'MarkAsClean\');">Mark As Clean</a></li>';
                            ActionLocked += '<li><a href="#"onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'DiscardHKP\');">Discard HKP</a></li>';
                            ActionLocked += '</ul>';
                            ActionLocked += '<ul>';
                            ActionLocked += '<li><a href="#"onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\' ,\'MarkAsDND\');">Mark As DND</a></li>';
                            ActionLocked += '</ul>';
                            ActionLocked += '</div>';
                            ActionLocked += '</div >';



                            if (data.data[key].CleanType_Term == 'Minimal') {
                                Lockedroomappend += '<div class="menuitem minimal-clean"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            else if (data.data[key].CleanType_Term == 'Full') {
                                Lockedroomappend += '<div class="menuitem full-clean"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            else {
                                Checkingroomappend += '<div class="menuitem"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            Lockedroomappend += ActionLocked;
                            Lockedroomappend += '</div >';
                        }

                        if (data.data[key].HKPStatus_Term == 'DND') {

                            var ActionDND = "";

                            ActionDND += '<div class="dropdown dropleft show">';
                            ActionDND += '<a class="btn action-dropdown-btn p-0" href = "#" role = "button" id = "dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                            ActionDND += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                            ActionDND += '</a>';
                            ActionDND += '<div class="dropdown-menu action-dropdown dropdown-actionMenu" aria-labelledby="dropdownMenuLink" >';
                            ActionDND += '<ul>';
                            ActionDND += '<li><a href="javascript:" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'Check\');">Check In</a></li>';
                            ActionDND += '</ul>';
                            ActionDND += '<ul>';
                            ActionDND += '<li><a href="" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'MarkAsClean\');">Mark As Clean</a></li>';
                            ActionDND += '<li><a href="#"onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'DiscardHKP\');">Discard HKP</a></li>';
                            ActionDND += '</ul>';
                            ActionDND += '<ul>';
                            ActionDND += '<li><a href="#" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'MarkAsLock\');">Mark As Locked</a></li>';
                            ActionDND += '</ul>';
                            ActionDND += '</div>';
                            ActionDND += '</div >';

                            if (data.data[key].CleanType_Term == 'Minimal') {
                                DNDroomappend += '<div class="menuitem minimal-clean"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            else if (data.data[key].CleanType_Term == 'Full') {
                                DNDroomappend += '<div class="menuitem full-clean"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            else {
                                DNDroomappend += '<div class="menuitem"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            DNDroomappend += ActionDND;
                            DNDroomappend += '</div >';
                        }

                        if (data.data[key].HKPStatus_Term == 'Service') {

                            var ActionService = "";

                            ActionService += '<div class="dropdown dropleft show">';
                            ActionService += '<a class="btn action-dropdown-btn p-0" href = "#" role = "button" id = "dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                            ActionService += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                            ActionService += '</a>';
                            ActionService += '<div class="dropdown-menu action-dropdown dropdown-actionMenu" aria-labelledby="dropdownMenuLink" >';
                            ActionService += '<ul>';
                            ActionService += '<li><a href="javascript:" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'Check\');">Mark As Dirty</a></li>';
                            ActionService += '</ul>';
                            ActionService += '<ul>';
                            ActionService += '<li><a href="" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'Inspected\');">Inspected In</a></li>';
                            ActionService += '<li><a href="#"onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'DiscardHKP\');">Discard HKP</a></li>';
                            ActionService += '</ul>';
                            ActionService += '<ul>';
                            ActionService += '<li><a href="#" onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\',\'MarkAsLock\');">Mark As Locked</a></li>';
                            ActionService += '<li><a href="#"onclick="MarkAsClean(\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].Updatelog + '\' ,\'MarkAsDND\');">Mark As DND</a></li>';
                            ActionService += '</ul>';
                            ActionService += '</div>';
                            ActionService += '</div >';

                            if (data.data[key].HKPType_Term == 'Clean') {
                                Servicedroomappend += '<div class="menuitem room-clean"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            else {
                                Servicedroomappend += '<div class="menuitem"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            Servicedroomappend += ActionService;
                            Servicedroomappend += '</div >';
                        }


                        if (data.data[key].HKPStatus_Term == 'Inspected') {

                            if (data.data[key].HKPType_Term == 'Clean') {
                                InspectedRoomppend += '<div class="menuitem room-clean"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            else {
                                InspectedRoomppend += '<div class="menuitem"><span>' + data.data[key].RoomNo + '</span>';
                            }
                            InspectedRoomppend += '</div >';
                        }

                        if (data.data[key].HKPStatus_Term == 'Default') {
                            DefaultRoomppend += '<div class="menuitem"><span>' + data.data[key].RoomNo + '</span>';
                            DefaultRoomppend += '</div >';
                        }

                    }
                    $("#Checkingroom").html("");
                    $("#Checkingroom").append(Checkingroomappend);
                    $("#Lockedroom").html("");
                    $("#Lockedroom").append(Lockedroomappend);
                    $("#DNDroom").html("");
                    $("#DNDroom").append(DNDroomappend);
                    $("#Servicedroom").html("");
                    $("#Servicedroom").append(Servicedroomappend);
                    $("#Inspectedroom").html("");
                    $("#Inspectedroom").append(InspectedRoomppend);
                    $("#Defaultroom").html("");
                    $("#Defaultroom").append(DefaultRoomppend);

                }
                else {
                    $('#HousekeepingListTable').hide();
                    $('#norecoadpage').removeClass('hide');
                }
            }

        },
        error: function (response) {
            RemoveSkeleton($("#HousekeepingListTable").parent());
            notify("error", "Error", response.message);

        }
    });
}

function MarkAsClean(companyID, propertyID, id, updatelog, MarkAsClean, MarkAsLock, MarkAsDND, Check, Inspected, DiscardHKP) {
    let data = {
        CompanyID: companyID,
        PropertyID: propertyID,
        HKPReservationID: id,
        Updatelog: updatelog,
        MenuText: MarkAsClean, MarkAsLock, MarkAsDND, Check, Inspected, DiscardHKP,
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/ManageHousekeeping/hkpMarkasClean`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        cache: false,
        beforeSend: function () {
        },
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (res) {
            if (res.success) {
                // notify("success", "Success", res.message);
                window.location.replace("/housekeeping/ManageHousekeeping/ScheduleHousekeeping");
            }
            else {
                notify("error", "Error", res.message);
            }
        },
        error: function (err) {
            notify("error", "Error", err.responseText);
        }
    });
}


//start hkphousekeepingroom

function ScheduleHkp() {
    $.ajax({
        type: "POST",
        url: `/housekeeping/ManageHousekeeping/hkpScheduleHousekeeping`,

        success: function (data) {
            $('#hkpmyModal').html(data);
            $("#hkpmyModal").modal('show');
            hkphousekeepingroom();


            $('.datepicker').datepicker({
                format: getDateFormat(),
                todayHighlight: true,
                weekStart: 0,
                autoclose: true,
                multidate: false,
            });

            $("#hkpCheckInDate").datepicker("update", new Date(startdate));
            var arr = startdate.split("/");
            var date = new Date(arr[2] + "-" + arr[1] + "-" + arr[0]);
            var d = date.getDate();
            var m = date.getMonth();
            var y = date.getFullYear();
            var minDate = new Date(y, m, d + 6);
            $("#hkpCheckOutDate").datepicker("update", new Date(minDate));
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closehkphousekeepingModal() {
    $('#hkpmyModal').html('');
    $("#hkpmyModal").modal('hide');
}

function hkphousekeepingroom(roomtype) {
    BindSkeleton('line', $("#housekeepingroomTable").parent());
   
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        StartDate: startdate,
        RoomTypeID: roomtype,
        
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/HkpWidget/hkpScheduleHousekeepingRoom`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                RemoveSkeleton($("#housekeepingroomTable").parent());
                if (data != null && data.data != null) {
                    if (data.data.length > 0) {
                        $('#housekeepingroomTable').empty();
                        var dataArray = [];
                        let RawNo = Object.keys(data.data[0]);
                        var tableHeaders = '<thead><tr class="Schedule-Housekeeping-header">';
                        $.each(RawNo, function (j, header) {

                            tableHeaders += "<th>" + header + "</th>";
                        });
                        tableHeaders += "</tr></thead>"
                        $('#housekeepingroomTable').append(tableHeaders)

                        var rawData = "<tbody>";
                        for (var i = 0; i < data.data.length; i++) {
                            rawData += "<tr>";
                            $.each(RawNo, function (j, header) {

                                if (data.data[i][header] != null && data.data[i][header] != '') {
                                    var HKPReservationID = data.data[i][header].substring(data.data[i][header].indexOf('|') + 1, 65)
                                    if (data.data[i][header].indexOf('Minimal-') >= 0) {
                                        rawData += '<td class="minimal-clean cursor_pointer" onclick="HkpMenu(\'' + HKPReservationID + '\')">' + data.data[i][header].substring(0, data.data[i][header].indexOf('|')) + '</td>';
                                    }
                                    else if (data.data[i][header].indexOf('Full-') >= 0) {
                                        rawData += '<td class="full-clean cursor_pointer" onclick="HkpMenu(\'' + HKPReservationID + '\')">' + data.data[i][header].substring(0, data.data[i][header].indexOf('|')) + '</td>';
                                    }
                                    else
                                        rawData += "<td>" + data.data[i][header] + "</td>";
                                }
                                else {
                                    rawData += "<td>" + data.data[i][header] + "</td>";
                                }
                            });

                            rawData += "</tr>";
                        }
                        rawData += "</tbody>";
                        // $('#housekeepingroomTable').DataTable().clear().destroy();
                        $('#housekeepingroomTable').append(rawData)
                        $('#housekeepingroomTable').DataTable({
                            "ordering": false,
                            "bDestroy": false,
                            "paging": false,
                            "searching": false,
                            "bPaginate": false,

                        });
                        retrieve: true;
                    }
                    else {
                        $('#housekeepingroomTable').hide();
                        $('#norecoadpage').removeClass('hide');
                    }
                   
                }
                else {
                    $('#housekeepingroomTable').hide();
                    $('#norecoadpage').removeClass('hide');
                }
            }
            else {
                notify("error", "Error", data.message);
                RemoveSkeleton($("#housekeepingroomTable").parent());
            }


        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#RoomTypeDatatable").parent());
        }
    });
}



function HkpMenu(HKPReservationID) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'HKPReservationID': HKPReservationID
    };
    $.ajax({
        type: "POST",
        url: `/housekeeping/ManageHousekeeping/AssignhkpSchedule?${$.param({ "HKPReservationID": HKPReservationID })}`,

        success: function (data) {
            $('#hkpHousekeeperModal').html(data);
            $("#hkpHousekeeperModal").modal('show');
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closehkpHousekeeperModal() {
    $('#hkpHousekeeperModal').html('');
    $("#hkpHousekeeperModal").modal('hide');
}


function SaveSelectHousekeeper() {
    let input = $("#frmScript").serialize();
    let HKPReservationID = $("#AssignHouseKeeper_HKPReservationID").val();

    if ($("#frmScript").valid()) {

        if (HKPReservationID != null || HKPReservationID != '') {
            $.ajax({
                type: "POST",
                url: `${baseURL}/ManageHousekeeping/UpdateselectHousekeeper`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_save");
                },
                success: function (data) {
                    if (data.success) {
                        hideSpinner("#btn_save");
                        notify("success", "Success", data.message);

                        $('#hkpHousekeeperModal').html('');
                        $("#hkpHousekeeperModal").modal('hide');
                        $('#housekeepingroomTable').DataTable().clear().destroy();
                        $('#housekeepingroomTable').empty();
                        hkphousekeepingroom();
                        
                    }
                    else {
                        hideSpinner("#btn_save");
                        notify("error", "Error", data.message);
                    }
                },
                error: function (err) {
                    hideSpinner("#btn_save");
                    notify("error", "Error", err.message);
                }
            });
        }
    }
}




function refreshTable() {
    $('#housekeepingroomTable').show();
    startdate = $("#hkpCheckInDate").val();
    var roomtype = $("#roomselect").val();
    $('#housekeepingroomTable').DataTable().clear().destroy();
    hkphousekeepingroom(roomtype);
}

//End hkphousekeepingroom




