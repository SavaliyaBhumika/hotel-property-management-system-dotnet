$('.datetimepicker').datetimepicker({
    format: `${getDateFormat()} ${getTimeformat().replace("mm", "ii").replace("MM", "ii").replace("m", "ii").replace("M", "ii")}`,
    todayHighlight: true,
    weekStart: 0,
    autoclose: true,
    multidate: false,
});

$(document).ready(function () {
    $("#ReservationEnquiry_CheckInDate").datetimepicker("update", new Date($("#ReservationEnquiry_CheckInDate").val()))
    $("#ReservationEnquiry_CheckOutDate").datetimepicker("update", new Date($("#ReservationEnquiry_CheckOutDate").val()))

    if ($("#ReservationEnquiry_EnquiryID").val() === "") {
        if (ResConfig_DefaultRoomTypeID() !== "") {
            $("#ReservationEnquiry_RoomTypeID").val(ResConfig_DefaultRoomTypeID());
            $("#ReservationEnquiry_RoomTypeName").val($("#ReservationEnquiry_RoomTypeID option:selected").text());
        }

        if (ResConfig_CheckInTime() !== "") {
            var CheckInDate = new Date($("#ReservationEnquiry_CheckInDate").val())
            CheckInDate = new Date(CheckInDate.getFullYear(), CheckInDate.getMonth(), CheckInDate.getDate(), parseInt(ResConfig_CheckInTime().split(":")[0]), parseInt(ResConfig_CheckInTime().split(":")[1]));
            $("#ReservationEnquiry_CheckInDate").datetimepicker("update", CheckInDate)
        }

        if (ResConfig_CheckOutTime() !== "") {
            var CheckOutDate = new Date($("#ReservationEnquiry_CheckOutDate").val())
            CheckOutDate = new Date(CheckOutDate.getFullYear(), CheckOutDate.getMonth(), CheckOutDate.getDate(), parseInt(ResConfig_CheckOutTime().split(":")[0]), parseInt(ResConfig_CheckOutTime().split(":")[1]));
            $("#ReservationEnquiry_CheckOutDate").datetimepicker("update", CheckOutDate)
        }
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
    if ($("#ReservationEnquiry_RoomTypeID").val() !== "") {
        $("#ReservationEnquiry_RoomTypeName").val($("#ReservationEnquiry_RoomTypeID option:selected").text());
    }
}

function fnRateIDChange() {
    fnIndicateRecalculateRateCard(true);
}

function fnCalculate_RatesAndServices() {
    if ($("#ReservationEnquiry_RoomTypeID").val() !== "" && $("#ReservationEnquiry_CheckInDate").val() !== "" && $("#ReservationEnquiry_CheckOutDate").val() !== "" && $("#ReservationEnquiry_RateID").val() !== "") {
        if ($("#ReservationEnquiry_RoomTypeID").val() !== "" && $("#ReservationEnquiry_CheckInDate").val() !== "" && $("#ReservationEnquiry_CheckOutDate").val() !== "" && $("#ReservationEnquiry_RateID").val() !== "") {
            fnCalculate_Rates({
                RateID: $("#ReservationEnquiry_RateID").val(),
                RoomTypeID: $("#ReservationEnquiry_RoomTypeID").val(),
                CheckInDate: $("#ReservationEnquiry_CheckInDate").val(),
                CheckOutDate: $("#ReservationEnquiry_CheckOutDate").val()
            });
        }

        fnIndicateRecalculateRateCard(false);
    }
    else {
        notify("error", "Error", "All Values Are Not Filled For Calculate Rates");
    }
}

function fnIndicateRecalculateRateCard(ChangeInReservation) {
    if (ChangeInReservation) {
        $("#btnCalculateRates").addClass("btn-danger");
        $("#btnCalculateRates").removeClass("btn-primary");
    }
    else {
        $("#btnCalculateRates").addClass("btn-primary");
        $("#btnCalculateRates").removeClass("btn-danger");
    }
}

function fnSetCheckOutDate() {
    $("#ReservationEnquiry_CheckOutDate").val("");
    if ($("#ReservationEnquiry_CheckInDate").val() !== "" && $("#ReservationEnquiry_StayType_Term").val() !== "" && $("#ReservationEnquiry_NoOfStay").val() !== "") {
        var CheckOutDate = new Date($("#ReservationEnquiry_CheckInDate").val());
        if ($("#ReservationEnquiry_StayType_Term").val().toUpperCase() === "MONTHLY") {
            CheckOutDate = CheckOutDate.setMonth(CheckOutDate.getMonth() + parseInt($("#ReservationEnquiry_NoOfStay").val()));
            CheckOutDate = new Date(CheckOutDate);
            CheckOutDate = CheckOutDate.setDate(CheckOutDate.getDate() - 1);
        }
        else {
            CheckOutDate = CheckOutDate.setDate(CheckOutDate.getDate() + parseInt($("#ReservationEnquiry_NoOfStay").val()));
        }
        CheckOutDate = new Date(CheckOutDate);
        if (ResConfig_CheckOutTime() !== "") {
            CheckOutDate = new Date(CheckOutDate.getFullYear(), CheckOutDate.getMonth(), CheckOutDate.getDate(), parseInt(ResConfig_CheckOutTime().split(":")[0]), parseInt(ResConfig_CheckOutTime().split(":")[1]));
        }

        $("#ReservationEnquiry_CheckOutDate").datetimepicker("update", CheckOutDate);
    }
    fnIndicateRecalculateRateCard(true);
}

function fnGetRateCard() {
    $("#ReservationEnquiry_RateID").empty();
    $("#ReservationEnquiry_RateID").append("<option value=''>Rate Card(s)</option>");
    if ($("#ReservationEnquiry_StayType_Term").val() !== "" && $("#ReservationEnquiry_RoomTypeID").val() !== "") {
        let input = {
            RateType_Term: "Room Rate",
            StayType_Term: $("#ReservationEnquiry_StayType_Term").val(),
            RoomTypeID: $("#ReservationEnquiry_RoomTypeID").val(),
            PageNum: 1,
            PageSize: 1500
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: `${getBaseURL()}/RateCard/GetRateCardListDDL`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            success: function (data) {
                if (data.success) {
                    if (data.data.length > 0) {
                        for (key in data.data) {
                            $("#ReservationEnquiry_RateID").append("<option value='" + data.data[key].rateID + "'>" + data.data[key].rateName + "</option>");
                        }

                        if (ResConfig_DefaultRateID() !== "") {
                            $("#ReservationEnquiry_RateID").val(ResConfig_DefaultRateID());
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

    if ($("#ReservationEnquiry_RoomTypeID").val() !== "" && $("#ReservationEnquiry_CheckInDate").val() !== "" && $("#ReservationEnquiry_CheckOutDate").val() !== "") {
        let input = {
            RoomTypeID: $("#ReservationEnquiry_RoomTypeID").val(),
            CheckInDate: $("#ReservationEnquiry_CheckInDate").val(),
            CheckOutDate: $("#ReservationEnquiry_CheckOutDate").val()
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: `${getBaseURL()}/Room/GetCalculateAllVacantRoom`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            success: function (data) {
                if (data.success) {
                    if (data.data.length > 0) {
                        $("#lblEnquiryAvailableRoom").text(data.data[0].VacantRooms + " AVL");
                    }
                }
            },
            error: function (response) {
                notify("error", "Error", response.message);
            }
        });



    }
    else {
        $("#lblEnquiryAvailableRoom").text("");
    }
}

fnGetCalculateAllVacantRoom();

if ($("#ReservationEnquiry_EnquiryID").val() !== "") {
    fnCalculate_Rates({
        RateID: $("#ReservationEnquiry_RateID").val(),
        RoomTypeID: $("#ReservationEnquiry_RoomTypeID").val(),
        CheckInDate: $("#ReservationEnquiry_CheckInDate").val(),
        CheckOutDate: $("#ReservationEnquiry_CheckOutDate").val()
    });
    fnIndicateRecalculateRateCard(false);
}

function fnSubmitEnquiry() {
    if (!$("#btnCalculateRates").hasClass("btn-danger")) {
        if ($("#frmRoomEnquiry").valid()) {
            let data = $("#frmRoomEnquiry").serialize();
            BindSkeleton('line', $("#frmRoomEnquiry div:first"));
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Reservation/ReservationEnquiryAddEdit`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + getToken(),
                    'Id': $("#ReservationEnquiry_EnquiryID").val()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_save");
                },
                success: function (res) {
                    RemoveSkeleton($("#frmRoomEnquiry div:first"));
                    if (data.statusCode === 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        if (res.data.length !== 0) {
                            if ($("#ReservationEnquiry_EnquiryID").val() != "") {
                                let actionData = {
                                    CompanyID: getEncryptedCompanyID(),
                                    PropertyID: gePropertyID(),
                                    AssociationID: $("#ReservationEnquiry_EnquiryID").val(),
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'ENQUIRY',
                                    OperationType_Term: 'UPDATE',
                                    EntityName: 'sls_reservationenquiry',
                                    APIName: `${getBaseURL()}/Reservation/ReservationEnquiryAddEdit`,
                                    MethodName: 'sls_reservationenquiry_Update',
                                    NewJSON: JSON.stringify(data),
                                    Narration: 'Enquiry ' + $("#ReservationEnquiry_InquiryNo").val() + ' is ' + 'Updated'
                                }
                                actionLog(actionData);
                            }
                            else {
                                let actionData = {
                                    CompanyID: getEncryptedCompanyID(),
                                    PropertyID: gePropertyID(),
                                    AssociationID: res.data.enquiryID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'ENQUIRY',
                                    OperationType_Term: 'INSERT',
                                    EntityName: 'sls_reservationenquiry',
                                    APIName: `${getBaseURL()}/Reservation/ReservationEnquiryAddEdit`,
                                    MethodName: 'sls_reservationenquiry_Insert',
                                    NewJSON: JSON.stringify(data),
                                    Narration: 'Enquiry ' + res.data.inquiryNo + ' is ' + 'Inserted'
                                }
                                actionLog(actionData);
                            }


                            hideSpinner("#btn_save");
                            notify("success", "Success",res.message);
                            window.location.href = "/frontdesk/Reservation/Enquiry";
                        }
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                },
                error: function (err) {
                    RemoveSkeleton($("#frmRoomEnquiry div:first"));
                    notify("error", "Error", err.message);
                    hideSpinner("#btn_save");
                }
            });
        }
    }
    else {
        notify("error", "Error", "You Can Not Save Enquiry Before Calculate Rates");
    }
}

function fnEnquiryAction(id, action) {
    if (action.toUpperCase() === "CLOSE") {
        window.location.href = "/frontdesk/Reservation/Enquiry";
    }
}

function fnopenModalMemberSearch() {
    var DefaultSearchValues = $("#ReservationEnquiry_MobileNo").val();

    if (DefaultSearchValues === "") {
        DefaultSearchValues = $("#ReservationEnquiry_FirstName").val();
    }

    if (DefaultSearchValues === "") {
        DefaultSearchValues = $("#ReservationEnquiry_LastName").val();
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
    BindSkeleton('line', $("#tblSearchMember").parent());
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
            RemoveSkeleton($("#tblSearchMember").parent());
        },
        error: function () {
            RemoveSkeleton($("#tblSearchMember").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });

}

$("#ReservationEnquiry_MobileNo, #ReservationEnquiry_EMail").focusout(function () {
    $("#divMemberDublicateMsgContainer").html("")
    if ($("#ReservationEnquiry_RefMemberID").val() === "") {
        $.ajax({
            type: "POST",
            /*data: JSON.stringify({ MobileNo: $("#ReservationEnquiry_MobileNo").val(), EmailID: $("#Member_EMail").val() }),*/
            url: getBaseURL() + '/Member/CheckMemberDublication?MobileNo=' + $("#ReservationEnquiry_MobileNo").val() + "&EmailID=" + $("#ReservationEnquiry_EMail").val(),
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + getToken()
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
    $("#ReservationEnquiry_RefMemberID").val("");
    $("#ReservationEnquiry_PermanentAddressID").val("");
    $("#ReservationEnquiry_MemberName").val("");
    $("#ReservationEnquiry_RefMemberID").val("");
    $("#ReservationEnquiry_Title").val("");
    $("#ReservationEnquiry_FirstName").val("");
    $("#ReservationEnquiry_LastName").val("");
    $("#ReservationEnquiry_MobileNo").val("");
    $("#ReservationEnquiry_EMail").val("");
    $("#ReservationEnquiry_Add1").val("");
    $("#ReservationEnquiry_Add2").val("");
    $("#ReservationEnquiry_City").val("");
    $("#ReservationEnquiry_ZipCode").val("");
    $("#ReservationEnquiry_State").val("");
    $("#ReservationEnquiry_Country").val("");
    $("#MemBankDetail_MemberID").val("");
    $("#MemBankDetail_MemBankDetailID").val("");
    $("#MemBankDetail_ACBankName").val("");
    $("#MemBankDetail_ACNo").val("");
    $("#MemBankDetail_ACHolderName").val("");
    $("#MemBankDetail_ACIFSCCode").val("");
    $("#MemBankDetail_ACBranchName").val("");
}

$("#ReservationEnquiry_MobileNo").keypress(function (e) {
    var a = [];
    var k = e.which;

    for (i = 48; i < 58; i++)
        a.push(i);

    if (!(a.indexOf(k) >= 0))
        e.preventDefault();
});