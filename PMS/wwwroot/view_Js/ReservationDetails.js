const baseURL = getBaseURL();
const tokenvalue = getToken();
let fnCalculate_RatesAndServicesChange = false;
let EnquiryID = "";
$('.datetimepicker').datetimepicker({
    format: `${getDateFormat()} ${getTimeformat().replace("mm", "ii").replace("MM", "ii").replace("m", "ii").replace("M", "ii")}`,
    todayHighlight: true,
    weekStart: 0,
    autoclose: true,
    multidate: false,
    startDate: new Date()
});

$(document).ready(function () {
    $("#Reservation_CheckInDate").datetimepicker("update", new Date($("#Reservation_CheckInDate").val()))
    $("#Reservation_CheckOutDate").datetimepicker("update", new Date($("#Reservation_CheckOutDate").val()))

    if ($("#Reservation_ReservationID").val() === "") {
        if (ResConfig_DefaultMOP_Term() !== "") {
            $("#Reservation_DefaultMOP_Term").val(ResConfig_DefaultMOP_Term());
        }

        if (ResConfig_DefaultRoomTypeID() !== "") {
            $("#Reservation_RoomTypeID").val(ResConfig_DefaultRoomTypeID());
            $("#Reservation_RoomTypeName").val($("#Reservation_RoomTypeID option:selected").text());
        }

        if (ResConfig_CheckInTime() !== "") {
            var CheckInDate = new Date($("#Reservation_CheckInDate").val())
            CheckInDate = new Date(CheckInDate.getFullYear(), CheckInDate.getMonth(), CheckInDate.getDate(), parseInt(ResConfig_CheckInTime().split(":")[0]), parseInt(ResConfig_CheckInTime().split(":")[1]));
            if (CheckInDate > new Date()) {
                $("#Reservation_CheckInDate").datetimepicker("update", CheckInDate)
            }
        }

        if (ResConfig_CheckOutTime() !== "") {
            var CheckOutDate = new Date($("#Reservation_CheckOutDate").val())
            CheckOutDate = new Date(CheckOutDate.getFullYear(), CheckOutDate.getMonth(), CheckOutDate.getDate(), parseInt(ResConfig_CheckOutTime().split(":")[0]), parseInt(ResConfig_CheckOutTime().split(":")[1]));
            $("#Reservation_CheckOutDate").datetimepicker("update", CheckOutDate)
        }
    }
});

//$('#reservationGuestPopupListTable').DataTable();

var ReservationCityData = [];

$.getJSON('../../json/CityStateCountry.json', function (data) {
    ReservationCityData = data;
});

$("#Member_City").typeahead({
    hint: true,
    highlight: true,
    minLength: 2,
    items: 10,
    source: function (request, response) {
        items = [];
        map = {};
        for (key in ReservationCityData) {
            if (ReservationCityData[key].city.toUpperCase().indexOf(request.toUpperCase()) >= 0) {
                var SearchValues = ReservationCityData[key].city + " , " + ReservationCityData[key].state + " , " + ReservationCityData[key].country;
                map[SearchValues] = ReservationCityData[key];
                items.push(SearchValues);
            }
        }
        response(items);
    },
    updater: function (item) {
        $("#Member_State").val(map[item].state);
        $("#Member_Country").val(map[item].country);
        return map[item].city;
    }
});

function fnCheckInDateChange() {
    fnSetCheckOutDate();
    fnGetCalculateAllVacantRoom();
}

function fnStayType_TermChange() {
    fnSetCheckOutDate();
    fnGetCalculateAllVacantRoom();
    fnGetRateCard();
}

function fnNoOfStayChange() {
    fnSetCheckOutDate();
    fnGetCalculateAllVacantRoom();

}

function fnCheckOutDateChange() {
    fnIndicateRecalculateRateCard(true);
    fnGetCalculateAllVacantRoom();
}

function fnRoomTypeIDChange() {
    fnIndicateRecalculateRateCard(true);
    fnGetCalculateAllVacantRoom();
    fnGetRateCard();
    BindGetAllVacantRoom();
    if ($("#Reservation_RoomTypeID").val() !== "") {
        $("#Reservation_RoomTypeName").val($("#Reservation_RoomTypeID option:selected").text());
    }
}

function fnRoomIDChange() {
    if ($("#Reservation_RoomID").val() !== "") {
        $("#Reservation_RoomNo").val($("#Reservation_RoomID option:selected").text());
    }
}

function fnDiscountIDChange() {
    fnIndicateRecalculateRateCard(true);
}

function fnOpenmodalReservationDeposit() {
    let input = {
        CompanyID: getCompanyID(),
        PropertyID: gePropertyID(),
        AssociationID: $("#Reservation_RoomTypeID").val(),
        RateID: $("#Reservation_RateID").val(),
        PageNum: 1,
        PageSize: 1500
    };
    BindAllDepositList(input);
    $("#modalReservationDeposit").modal();
}

function fnRateIDChange() {
    fnIndicateRecalculateRateCard(true);
}

function fnCalculate_RatesAndServices() {

    if ($("#Reservation_RoomTypeID").val() !== "" && $("#Reservation_CheckInDate").val() !== "" && $("#Reservation_CheckOutDate").val() !== "" && $("#Reservation_RateID").val() !== "") {
        if ($("#Reservation_RoomTypeID").val() !== "" && $("#Reservation_CheckInDate").val() !== "" && $("#Reservation_CheckOutDate").val() !== "" && $("#Reservation_RateID").val() !== "") {
            fnCalculate_Rates({
                RateID: $("#Reservation_RateID").val(),
                RoomTypeID: $("#Reservation_RoomTypeID").val(),
                CheckInDate: $("#Reservation_CheckInDate").val(),
                CheckOutDate: $("#Reservation_CheckOutDate").val()
            });
        }

        if ($("#Reservation_CheckInDate").val() !== "" && $("#Reservation_CheckOutDate").val() !== "" && $("#Reservation_RateID").val() !== "") {
            fnResserviceListCalculateServiceRates({
                RateID: $("#Reservation_RateID").val(),
                CheckInDate: $("#Reservation_CheckInDate").val(),
                CheckOutDate: $("#Reservation_CheckOutDate").val(),
                RoomTypeID: $("#Reservation_RoomTypeID").val()
            });
        }
        fnCalculate_RatesAndServicesChange = true;
        fnIndicateRecalculateRateCard(false);
    }
    else {
        notify("error", "Error", "All values are not filled for calculate rates");
    }
}

function fnIndicateRecalculateRateCard(ChangeInReservation) {
    if (ChangeInReservation) {
        $("#btnCalculateRates").addClass("btn-danger height-for-dangerbtn");
        $("#btnCalculateRates").removeClass("btn-primary");
    }
    else {
        $("#btnCalculateRates").addClass("btn-primary");
        $("#btnCalculateRates").removeClass("btn-danger height-for-dangerbtn");
    }
}

function fnSetCheckOutDate() {
    $("#Reservation_CheckOutDate").val("");
    if ($("#Reservation_CheckInDate").val() !== "" && $("#Reservation_StayType_Term").val() !== "" && $("#Reservation_NoOfStay").val() !== "") {
        var CheckOutDate = new Date($("#Reservation_CheckInDate").val());
        $('#Reservation_CheckOutDate').datetimepicker('setStartDate', CheckOutDate);
        if ($("#Reservation_StayType_Term").val().toUpperCase() === "MONTHLY") {
            var AddExtraMonth = 0;
            if (CheckOutDate.getDate() > 1) {
                AddExtraMonth = 1;
            }
            CheckOutDate = CheckOutDate.setMonth(CheckOutDate.getMonth() + parseInt($("#Reservation_NoOfStay").val()) + AddExtraMonth);
            CheckOutDate = new Date(CheckOutDate);
            //CheckOutDate = CheckOutDate.setDate(CheckOutDate.getDate() - 1);
            CheckOutDate = CheckOutDate.setDate(0);
        }
        else {
            CheckOutDate = CheckOutDate.setDate(CheckOutDate.getDate() + parseInt($("#Reservation_NoOfStay").val()));
        }
        CheckOutDate = new Date(CheckOutDate);
        if (ResConfig_CheckOutTime() !== "") {
            CheckOutDate = new Date(CheckOutDate.getFullYear(), CheckOutDate.getMonth(), CheckOutDate.getDate(), parseInt(ResConfig_CheckOutTime().split(":")[0]), parseInt(ResConfig_CheckOutTime().split(":")[1]));
        }
        //

        $("#Reservation_CheckOutDate").datetimepicker("update", CheckOutDate);
    }
    fnIndicateRecalculateRateCard(true);
}

function fnGetRateCard() {
    $("#Reservation_RateID").empty();
    $("#Reservation_RateID").append("<option value=''>Rate Card(s)</option>");
    if ($("#Reservation_StayType_Term").val() !== "" && $("#Reservation_RoomTypeID").val() !== "") {
        let input = {
            RateType_Term: "Room Rate",
            StayType_Term: $("#Reservation_StayType_Term").val(),
            RoomTypeID: $("#Reservation_RoomTypeID").val(),
            PageNum: 1,
            PageSize: 1500
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: `${baseURL}/RateCard/GetRateCardListDDL`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            success: function (data) {
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                else if (data.success) {
                    if (data.data.length > 0) {
                        for (key in data.data) {
                            $("#Reservation_RateID").append("<option value='" + data.data[key].rateID + "'>" + data.data[key].rateName + "</option>");
                        }

                        if (ResConfig_DefaultRateID() !== "") {
                            $("#Reservation_RateID").val(ResConfig_DefaultRateID());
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

function fnGetCalculateAllVacantRoom() {


    if ($("#Reservation_RoomTypeID").val() !== "" && $("#Reservation_CheckInDate").val() !== "" && $("#Reservation_CheckOutDate").val() !== "") {
        let input = {
            RoomTypeID: $("#Reservation_RoomTypeID").val(),
            CheckInDate: $("#Reservation_CheckInDate").val(),
            CheckOutDate: $("#Reservation_CheckOutDate").val()
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: `${baseURL}/Room/GetCalculateAllVacantRoom`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            success: function (data) {
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                else if (data.success) {
                    if (data.data.length > 0) {
                        $("#lblResAvailableRoom").text(data.data[0].VacantRooms + " AVL");
                    }
                }
            },
            error: function (response) {
                notify("error", "Error", response.message);
            }
        });



    }
    else {
        $("#lblResAvailableRoom").text("");
    }
}

function BindGetAllVacantRoom() {
    $("#Reservation_RoomID").empty();
    $("#Reservation_RoomID").append("<option value=''>Room No</option>");

    if ($("#Reservation_RoomTypeID").val() !== "" && $("#Reservation_CheckInDate").val() !== "" && $("#Reservation_CheckOutDate").val() !== "") {
        let inputRm = {
            RoomTypeID: $("#Reservation_RoomTypeID").val(),
            CheckInDate: $("#Reservation_CheckInDate").val(),
            CheckOutDate: $("#Reservation_CheckOutDate").val(),
            IsForTotal: false,
            ReservationIDs: $("#Reservation_ReservationID").val()
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(inputRm),
            url: `${baseURL}/Room/GetAllVacantRoom`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            success: function (data) {
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                else if (data.success) {
                    if (data.data.length > 0) {
                        for (key in data.data) {
                            $("#Reservation_RoomID").append("<option value='" + data.data[key].RoomID + "'>" + data.data[key].RoomNo + "</option>");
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


function fnopenModalMemberSearch() {
    var DefaultSearchValues = $("#Member_MobileNo").val();

    if (DefaultSearchValues === "") {
        DefaultSearchValues = $("#Member_FirstName").val();
    }

    if (DefaultSearchValues === "") {
        DefaultSearchValues = $("#Member_LastName").val();
    }

    BindMemberList(DefaultSearchValues, {
        MemberID: "",
        MemberType_Term: "",
        Nationality_Term: "",
        Gender_Term: "",
        Status_Term: "",
        MobileNo: "",
        MobileNo2: "",
        EMail: ""
    });
    $("#modalMemberSearch").modal();
}

fnGetCalculateAllVacantRoom();

if ($("#Reservation_ReservationID").val() !== "") {
    fnGetResBlockDateRateList({
        ReservationID: $("#Reservation_ReservationID").val(),
        CompanyID: "",
        PropertyID: ""
    });

    fnGetResServiceList({
        ReservationID: $("#Reservation_ReservationID").val(),
        CompanyID: "",
        PropertyID: ""
    });

    fnGetReservationDepositList({
        CompanyID: "",
        PropertyID: "",
        ReservationID: $("#Reservation_ReservationID").val(),
        MemberID: "",
        FolioID: "",
        TransactionType_Term: "Deposit Received"
    });
}
else {
    var eidURL = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    if (eidURL[0].split('=')[0] == "eid" && eidURL[0].split('=')[1] != "") {
        EnquiryID = eidURL[0].split('=')[1];
        fnCalculate_RatesAndServices();
    }
}

function fnSubmitReservation() {
    if (!$("#btnCalculateRates").hasClass("btn-danger")) {
        if ($("#frmReservation").valid()) {
            let data = $("#frmReservation").serialize();
            var newjsonobj = [];
            var Reservationobj = [].reduce.call($("[name^='Reservation.']"), (a, b) => (a[b.name] = b.value, a), {});
            var Memberobj = [].reduce.call($("[name^='Member.']"), (a, b) => (a[b.name] = b.value, a), {});
            var MemBankDetailobj = [].reduce.call($("[name^='MemBankDetail.']"), (a, b) => (a[b.name] = b.value, a), {});
            newjsonobj.push({ "Reservation": Reservationobj });
            newjsonobj.push({ "Member": Memberobj });
            newjsonobj.push({ "MemBankDetail": MemBankDetailobj });
            var json = JSON.stringify(newjsonobj, 0, 4);
            BindSkeleton('line', $("#frmReservation div:first"));
            $.ajax({
                type: "POST",
                url: `${baseURL}/Reservation/ReservationAddEdit`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue,
                    'Id': $("#Reservation_ReservationID").val()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_save");
                },
                success: function (res) {
                    RemoveSkeleton($("#frmReservation div:first"));
                    if (res.statusCode === 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        var OperationType_Term = "INSERT";
                        if ($("#Reservation_ReservationID").val() !== "") {
                            OperationType_Term = 'UPDATE';
                        }
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: res.data.reservationID,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'RESERVATION',
                            OperationType_Term: OperationType_Term,
                            EntityName: 'res_reservation',
                            APIName: `${baseURL}/Reservation/ReservationAddEdit`,
                            MethodName: 'res_Reservation_Insert_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Reservation ' + res.data.reservationNo + ' is ' + OperationType_Term
                        }
                        actionLog(actionData);
                        if (res.data.length !== 0) {
                            hideSpinner("#btn_save");

                            if (EnquiryID != "") {
                                $.ajax({
                                    type: "POST",
                                    data: {},
                                    url: `${baseURL}/Reservation/EnquiryUpdateReservationID?eid=${EnquiryID}&rid=${res.data.reservationID}`,
                                    contentType: "application/json;charset=utf-8",
                                    dataType: "json",
                                    async: true,
                                    headers: {
                                        'Authorization': 'Bearer ' + getToken()
                                    },
                                });
                            }

                            Swal.fire({
                                icon: 'success',
                                title: "Reservation <b>" + res.data.reservationNo + "</b> saved successfully",
                                html: '<button class="btn btn-primary" onclick=fnReservationAction("' + res.data.reservationID + '","New")>New</button><button class="btn btn-primary" onclick=fnReservationAction("' + res.data.reservationID + '","Edit")>Edit</button><button class="btn btn-primary" onclick=fnReservationAction("' + res.data.reservationID + '","Close")>Close</button><button class="btn btn-primary" onclick=fnReservationAction("' + res.data.reservationID + '","Email")>Email</button>',
                                type: "warning",
                                showConfirmButton: false,
                                showCancelButton: false,
                                allowOutsideClick: false,
                                allowEscapeKey: false
                            });
                        }
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                },
                error: function (err) {
                    RemoveSkeleton($("#frmReservation div:first"));
                    notify("error", "Error", err.message);
                    hideSpinner("#btn_save");
                }
            });
        }
    }
    else {
        notify("error", "Error", "You can not submit reservation before calculate rates");
    }
}

function fnReservationAction(id, action) {
    if (action.toUpperCase() === "NEW") {
        window.location.href = "/frontdesk/Reservation/Details?data=" + tokenvalue;
    }
    else if (action.toUpperCase() === "EDIT") {
        window.location.href = "/frontdesk/Reservation/Details?id=" + id + "&data=" + tokenvalue;
    }
    else if (action.toUpperCase() === "CLOSE") {
        window.location.href = "/frontdesk/Reservation/List";
    }
    else if (action.toUpperCase() === "EMAIL") {
        fnsendConformationEmail(id);
    }
}

function fnCallSaveDepositFunctionFromBasePageWithPara() {
    if ($("#Reservation_ReservationID").val() !== "" && $("#Reservation_MemberID").val() !== "" && $("#Reservation_MemberFolioID").val() !== "") {
        fnSaveDeposit($("#Reservation_ReservationID").val(), $("#Reservation_MemberFolioID").val(), $("#Reservation_MemberID").val(), $("#Reservation_ReservationNo").val());
    }
}

function fnCallSaveResServiceFunctionFromBasePageWithPara() {
    if ($("#Reservation_ReservationID").val() !== "" && !fnCalculate_RatesAndServicesChange) {
        fnSaveReServices($("#Reservation_ReservationID").val());
    }
}

function ConfirmedReservationStatus() {
    if ($("#Reservation_ReservationStatus_Term").val().toUpperCase() === "UNCONFIRMED" && $("#Reservation_ReservationID").val() !== "") {
        let input = {
            ReservationID: $("#Reservation_ReservationID").val(),
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: `${getBaseURL()}/Reservation/ConfirmedReservationStatus`,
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
                    $("#Reservation_ReservationStatus_Term").val(data.data);
                    $("#lblResStatus").text(data.data);
                    $(".status-label-alignment").removeClass('status-bg-img-UnConfirmed').addClass("status-bg-img-" + data.data)
                    $("#Reservation_RoomID").removeAttr("disabled").removeAttr("readonly");

                }
            },
            error: function (response) {
                notify("error", "Error", response.message);
            }
        });
    }
}

function fnCallSaveMemberBankDetailsFunctionFromBasePageWithPara() {
    if ($("#Reservation_MemberID").val() !== "") {
        var data = {
            MemBankDetailID: $("#MemBankDetail_MemBankDetailID").val(),
            MemberID: $("#Reservation_MemberID").val(),
            ACHolderName: $("#MemBankDetail_ACHolderName").val(),
            ACBankName: $("#MemBankDetail_ACBankName").val(),
            ACBranchName: $("#MemBankDetail_ACBranchName").val(),
            ACNo: $("#MemBankDetail_ACNo").val(),
            ACIFSCCode: $("#MemBankDetail_ACIFSCCode").val(),
            IsActive: true,
            UpdateLog: $("#MemBankDetail_UpdateLog").val(),
        }

        fnSaveMemberBankDetails(data, $("#Reservation_ReservationID").val());
    }
}

function fnMemberSearchOpenModal(MemberId, loadertarget) {
    BindSkeleton('line', $(loadertarget));
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'MemberId': MemberId,
        'isNew': false
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberAddUpdate',
        data: data,
        success: function (data) {
            $('#memberModal').html(data);
            $("#memberModal").modal('show');
            $("#frmMember").removeData('validator');
            $("#frmMember").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmMember");
            $("#Add").addClass('hide');
            $("#Edit").removeClass('hide');
            $("#ShowMenu").removeClass('hide');
            RemoveSkeleton($(loadertarget));
        },
        error: function () {
            RemoveSkeleton($(loadertarget));
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function openHistoryModal(memberId, firstName, lastName, contactNo) {
    BindSkeleton('line', $("#memberListTable").parent());
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'PropertyId': gePropertyID(),
        'MemberId': memberId,
        'FirstName': firstName,
        'LastName': lastName,
        'ContactNo': contactNo
    }
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberHistory',
        data: data,
        success: function (data) {
            $('#memberHistoryModal').html(data);
            $("#memberHistoryModal").modal('show');
            RemoveSkeleton($("#memberListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#memberListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });

}

$("#Member_MobileNo, #Member_EMail").focusout(function () {
    $("#divMemberDublicateMsgContainer").html("")
    if ($("#Member_MemberID").val() === "") {
        $.ajax({
            type: "POST",
            /*data: JSON.stringify({ MobileNo: $("#Member_MobileNo").val(), EmailID: $("#Member_EMail").val() }),*/
            url: baseURL + '/Member/CheckMemberDublication?MobileNo=' + $("#Member_MobileNo").val() + "&EmailID=" + $("#Member_EMail").val(),
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            success: function (data) {
                if (!data.success) {
                    $("#divMemberDublicateMsgContainer").html(data.message)
                }
            },
            error: function (response) {

            }
        });
    }
})

function fnClearMemberSelectionAllData() {
    $("#Reservation_MemberID").val("");
    $("#Member_PermanentAddressID").val("");
    $("#Reservation_MemberName").val("");
    $("#Member_MemberID").val("");
    $("#Member_Title").val("");
    $("#Member_FirstName").val("");
    $("#Member_LastName").val("");
    $("#Member_MobileNo").val("");
    $("#Member_EMail").val("");
    $("#Member_Add1").val("");
    $("#Member_Add2").val("");
    $("#Member_City").val("");
    $("#Member_ZipCode").val("");
    $("#Member_State").val("");
    $("#Member_Country").val("");
    $("#MemBankDetail_MemberID").val("");
    $("#MemBankDetail_MemBankDetailID").val("");
    $("#MemBankDetail_ACBankName").val("");
    $("#MemBankDetail_ACNo").val("");
    $("#MemBankDetail_ACHolderName").val("");
    $("#MemBankDetail_ACIFSCCode").val("");
    $("#MemBankDetail_ACBranchName").val("");
}

function fnsendConformationEmail(ReservationID) {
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
                    window.location.href = "/frontdesk/Reservation/Details?id=" + ReservationID + "&data=" + tokenvalue;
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

function ResHouseKeeping(ReservationID, RoomID, MemberName, ReservationNo, RoomNo) {
    $.ajax({
        type: "POST",
        url: `/frontdesk/Folio/ReservationHouseKeeping?${$.param({ "reservationId": ReservationID, "roomId": RoomID, "folioName": MemberName, "reservationno": ReservationNo, "Roomno": RoomNo })}`,

        success: function (data) {
            $('#ReservationHouseKeepingmodel').html(data);
            $("#ReservationHouseKeepingmodel").modal('show');
            hkpReservationHouseKeeping(ReservationID, RoomID);
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}
function closeReservationHouseKeepingModal() {
    $('#ReservationHouseKeepingmodel').html('');
    $("#ReservationHouseKeepingmodel").modal('hide');
}
function hkpReservationHouseKeeping(ReservationID, RoomID) {
    BindSkeleton('line', $("#viewFolioHouseKeepTable").parent());

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        ReservationID: ReservationID,
        RoomID: RoomID,

    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Housekeeping/GetReservationHouseKeepingList`,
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
                RemoveSkeleton($("#viewFolioHouseKeepTable").parent());
                if (data != null && data.data != null) {

                    var dataArray = [];
                    for (key in data.data) {
                        var CleanType_TermToAppend = "";

                        CleanType_TermToAppend += '<select id="resCleanTypeTerm_' + key + '" name="" onchange="hideshowsavebuttone(this)">';
                        if (data.data[key].CleanType_Term == 'Full') {
                            CleanType_TermToAppend += ' <option value="Full" Selected>Full</option>';
                            CleanType_TermToAppend += ' <option value="Minimal">Minimal</option>';
                        }
                        else {

                            CleanType_TermToAppend += ' <option value="Full" >Full</option>';
                            CleanType_TermToAppend += ' <option value="Minimal" Selected>Minimal</option>';
                        }
                        CleanType_TermToAppend += ' </select>';

                        var CleanTypeHouseKeeperNote = "";
                        if (data.data[key].HouseKeeperNote != null && data.data[key].HouseKeeperNote != '') {
                            CleanTypeHouseKeeperNote += '<input class="input-field-custom"  type="text" id="hkpNotsAdd_' + key + '" name="addnots" value=" ' + data.data[key].HouseKeeperNote + '" onchange="hideshowbuttone(this)">';
                        }
                        else {
                            CleanTypeHouseKeeperNote += '<input class="input-field-custom"  type="text" id="hkpNotsAdd_' + key + '" name="addnots" value="" onchange="hideshowbuttone(this)">';
                        }

                        var ActionToAppend = "";
                        ActionToAppend += '<a class="cursor-pointer hide" onclick="SaveReservationHouseKeeping(\'' + data.data[key].HKPReservationID + '\',\'' + data.data[key].CompanyID + '\',\'' + data.data[key].PropertyID + '\',\'' + key + '\')">Save</a>';

                        dataArray.push({ "HKPDate": data.data[key].HKPDate, "CleanType_Term": CleanType_TermToAppend, "hkpHouseKeeperNote": CleanTypeHouseKeeperNote, "action": ActionToAppend });

                    }
                    $('#viewFolioHouseKeepTable').DataTable({
                        data: dataArray,
                        columns: [
                            {
                                "data": "HKPDate",
                                "render": function (data, type, row, meta) {
                                    return $.fn.datepicker.DPGlobal.formatDate(new Date(data), getDateFormat(), "en");
                                }

                            },
                            {
                                "data": "CleanType_Term",
                            },
                            {
                                "data": "hkpHouseKeeperNote",
                            },
                            {
                                "data": "action",
                            }
                        ],
                        "ordering": false,
                        "bDestroy": false,
                        "paging": false,
                        "searching": false,
                        "bPaginate": false,
                        retrieve: true,
                    });

                }
                else {
                    $('#viewFolioHouseKeepTable').hide();
                    $('#norecoadpage').removeClass('hide');
                }
            }
            else {
                notify("error", "Error", data.message);
                RemoveSkeleton($("#viewFolioHouseKeepTable").parent());
            }


        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#viewFolioHouseKeepTable").parent());
        }
    });
}

function hideshowsavebuttone(obj) {
    $(obj).val();
    $(obj).parents("tr").find(".cursor-pointer.hide").removeClass("hide")
}
function hideshowbuttone(obj) {
    $(obj).val();
    $(obj).parents("tr").find(".cursor-pointer.hide").removeClass("hide")
}

function SaveReservationHouseKeeping(HKPReservationID, CompanyID, PropertyID, rowno) {

    let input = {
        CompanyID: CompanyID,
        PropertyID: PropertyID,
        HKPReservationID: HKPReservationID,
        CleanType_Term: $('#resCleanTypeTerm_' + rowno).val(),
        HouseKeeperNote: $('#hkpNotsAdd_' + rowno).val(),
    }
    $.ajax({
        type: "POST",
        url: `${baseURL}/Housekeeping/UpdateReservationHouseKeeping`,
        dataType: 'json',
        contentType: 'application/json;charset=utf-8',
        data: JSON.stringify(input),
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        beforeSend: function () {
            showSwitchDashboardSpinner("#btn_save");
        },
        success: function (data) {
            if (data.success) {
                notify("success", "Success", data.message);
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

$("#Member_MobileNo").keypress(function (e) {
    var a = [];
    var k = e.which;

    for (i = 48; i < 58; i++)
        a.push(i);

    if (!(a.indexOf(k) >= 0))
        e.preventDefault();
});

function ViewFolio(folioId, reservationId, folioName, memberId, roomId) {
    var base_url = window.location.origin;
    var url = base_url + `/frontdesk/folio/ViewFolio?${$.param({ "data": tokenvalue, "folioId": folioId, "reservationId": reservationId, "folioName": folioName, "memberId": memberId, "roomId": roomId })}`;

    window.location.href = url;

}