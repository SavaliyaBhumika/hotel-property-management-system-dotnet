//const baseURL = getBaseURL();
//const tokenvalue = getToken();
let Row = 0;
function deleteRaw(rowno) {
    $("#RawID_" + rowno).remove();
}
function openTicketModel(ticketId, type) {
    BindSkeleton('line', $('.table-responsive').parent());
    $.ajax({
        type: "POST",
        url: `/Ticket/TicketDetail?${$.param({ "ticketId": ticketId, "isNew": type })}`,
        processData: false,
        cache: false,
        success: function (data) {
            RemoveSkeleton($('.table-responsive').parent());

            $('#modalTicket').html(data);
            $("#modalTicket").modal({
                backdrop: 'static',
                keyboard: true,
                show: true
            });
            $("#ticketForm").removeData('validator');
            $("#ticketForm").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#ticketForm");

            $('.datepicker').datepicker({
                format: getDateFormat(),
                todayHighlight: true,
                pickTime: false,
                weekStart: 0,
                startDate: '1d',
                multidate: false,
                autoclose: true,
                minDate: new Date()
            });
            $(".datepicker").datepicker("update", new Date());
            $("[data-convert-date]").each(function () {
                if ($(this).attr("data-convert-date") != "") {
                    $(this).text($.fn.datepicker.DPGlobal.formatDate(new Date($(this).attr("data-convert-date")), getDateFormat(), "en"))
                }
            });
            getUserandVendorList();
            Row = $("#TicketAssignTable tbody").find('tr').length;
            //let url = window.location.href;
            //if (url.includes("housekeeping")) {
            //    $('#location').text('Housekeeping');
            //    $('#ticketModel_Location_Term').val('Housekeeping');

            //}
            //else if (url.includes("frontdesk")) {
            //    $('#location').text('FrontDesk');
            //}
            //else if (url.includes("backoffice")) {
            //    $('#location').text('BackOffice');
            //}
            //else {
            //    $('#location').text('Property');
            //}
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            return false;
        }
    });
}

function closeTicketModal() {
    $('#modalTicket').html('');
    $("#modalTicket").modal('hide');
}

function getRoomListFromRoomType() {
    $("#ticketModel_RoomID").empty();
    $("#ticketModel_RoomID").append("<option value=''>Select Room</option>");
    let input = {
        CompanyID: getCompanyID(),
        PropertyID: gePropertyID(),
        RoomTypeID: $("#ticketModel_RoomTypeID").val(),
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
                        $("#ticketModel_RoomID").append("<option value='" + data.data[key].roomID + "'>" + data.data[key].roomNo + "</option>");
                    }
                }
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

function fnShowHideAssign() {
    if ($('#allocateYes').prop('checked')) {
        $('#divAssign').removeClass('hide');
        getUserandVendorList();
    }
    else {
        $('#divAssign').addClass('hide');
    }
}

function getUserandVendorList() {
    $("#TicketAssignTo").empty();
    $("#TicketAssignTo").append("<option value=''>Select Assign To</option>");
    let url = '';
    let input = {};
    if ($('#User').prop('checked')) {
        $('#assignType').val('User');
        url = `${getBaseURL()}/User/GetUserListDDL`;
        input = {
            CompanyID: getCompanyID(),
            PageNum: 1,
            PageSize: 1000
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: url,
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
                            $("#TicketAssignTo").append("<option value='" + data.data[key].userID + "'>" + data.data[key].displayUserName + "</option>");
                        }
                    }
                }
            },
            error: function (response) {
                notify("error", "Error", response.message);
            }
        });
    }
    else {
        $('#assignType').val('Vender');
        url = `${getBaseURL()}/HkpWidget/GetaccountVendorsList`;
        input = {
            CompanyID: getCompanyID(),
            PageNum: 1,
            PageSize: 1000
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(input),
            url: url,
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
                            $("#TicketAssignTo").append("<option value='" + data.data[key].vendorID + "'>" + data.data[key].companyName + "</option>");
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

function addNewRecord() {
    if ($("#TicketAssignTo").val() == '' || $("#startDate").val() == '' || $("#endDate").val() == '') {
        notify("error", "Error", "Please Fill All Value");
        return false;
    }
    let ActionToAppend = '';
    ActionToAppend += '<a id="delete" class="btn table-btns table-delete-button" onclick="deleteRaw(\'' + Row + '\')"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/

    var tr = "<tr id='RawID_" + Row + "'>";
    tr += "<td>" + $("#TicketAssignTo").find(':selected').text() + "</td>";
    tr += "<td>" + $("#startDate").val() + "</td>";
    tr += "<td>" + $("#startDate").val() + "</td>";
    tr += "<td>Open</td>";
    tr += "<td>" + $("#assignType").val() + "</td>";
    tr += "<td>" + ActionToAppend + "</td>";
    tr += "<input type='hidden' id='assignId_" + Row + "' value='" + $("#TicketAssignTo").val() + "'>";
    tr += "<input type='hidden' id='ticketStartDate_" + Row + "' value='" + $("#startDate").val() + "'>";
    tr += "<input type='hidden' id='ticketEndDate_" + Row + "' value='" + $("#endDate").val() + "'>";
    tr += "<input type='hidden' id='ticketStatus_" + Row + "' value='Open'>";
    tr += "<input type='hidden' id='ticketType_" + Row + "' value='" + $("#assignType").val() + "'>";
    tr += "<input type='hidden' id='ticketRemarks_" + Row + "' value='" + $("#Remarks").val() + "'>";

    $("#TicketAssignTable").append(tr);
    $("#TicketAssignTo").val('')
    $("#Remarks").val('')
    Row = Row + 1;
}

function InsertTicket(isNew) {
    $("#ticketModel_TicketStatus_Term").val('Open');

    let itemList = [];
    let dataArray = $("#TicketAssignTable").find('tr');
    let lenth = parseInt(dataArray.length);
    for (var i = 0; i < lenth; i++) {
        if ($("#assignId_" + i).val() != '' && $("#assignId_" + i).val() != undefined) {
            let addItem = {
                "AssignTo": $("#assignId_" + i).val(), "AssignType_Term": $("#ticketType_" + i).val(), "StartDate": $("#ticketStartDate_" + i).val(),
                "EndDate": $("#ticketEndDate_" + i).val(), "AssignOn": new Date().toISOString(),
                "Remarks": $("#ticketRemarks_" + i).val(), "AssignBy": getUserDisplayName()
            };
            itemList.push(addItem);
        }
    }
    let input = $("#ticketForm")[0];
    var formDataObject = new FormData(input); // using additional FormData object
    formDataObject.append('ticketModel.RoomID', $("#ticketModel_RoomID").val());
    for (var j = 0; j < itemList.length; j++) {

        formDataObject.append('ticketDetailModel[' + j + '].AssignTo', itemList[j].AssignTo);
        formDataObject.append('ticketDetailModel[' + j + '].AssignType_Term', itemList[j].AssignType_Term);
        formDataObject.append('ticketDetailModel[' + j + '].StartDate', itemList[j].StartDate);
        formDataObject.append('ticketDetailModel[' + j + '].EndDate', itemList[j].EndDate);
        formDataObject.append('ticketDetailModel[' + j + '].AssignOn', itemList[j].AssignOn);
        formDataObject.append('ticketDetailModel[' + j + '].Remarks', itemList[j].Remarks);
        formDataObject.append('ticketDetailModel[' + j + '].AssignBy', itemList[j].AssignBy);
    }
    let data = {
        ticketModel: $("#ticketForm").serialize(),
        ticketDetailModel: JSON.stringify(itemList),
    };
    let json = data;
    if ($('#ticketForm').valid()) {
        showSwitchDashboardSpinner("#btn_Ticket_save");

        if (isNew) {
            $.ajax({
                type: "POST",
                data: formDataObject,
                url: `${getBaseURL()}/Ticket/InsertHKPTicket`,
                enctype: 'multipart/form-data',
                processData: false,
                contentType: false,
                cache: false,
                dataType: "json",
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                success: function (data) {
                    hideSpinner("#btn_Ticket_save");
                    if (data.statusCode === 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        notify("success", "Success", data.message);
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: data.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Ticket Insert',
                            OperationType_Term: 'INSERT',
                            EntityName: 'hkp_Ticket',
                            APIName: `${getBaseURL()}/Ticket/InsertHKPTicket`,
                            MethodName: 'hkp_Ticket_Insert',
                            NewJSON: json,//JSON.stringify(input),
                            Narration: 'Ticket For ' + $("#ticketModel_TicketTitle").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        closeTicketModal();
                    }
                },
                error: function (response) {
                    hideSpinner("#btn_Ticket_save");
                    notify("error", "Error", response.message);
                }
            });
        }
        else {
            $.ajax({
                type: "POST",
                data: formDataObject,
                url: `${getBaseURL()}/Ticket/UpdateHKPTicket`,
                enctype: 'multipart/form-data',
                processData: false,
                contentType: false,
                cache: false,
                dataType: "json",
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                success: function (data) {
                    hideSpinner("#btn_Ticket_save");
                    if (data.statusCode === 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        notify("success", "Success", data.message);
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: data.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Ticket Insert',
                            OperationType_Term: 'Update',
                            EntityName: 'hkp_Ticket',
                            APIName: `${getBaseURL()}/Ticket/UpdateHKPTicket`,
                            MethodName: 'hkp_Ticket_Update',
                            NewJSON: json,//JSON.stringify(input),
                            Narration: 'Ticket For ' + $("#ticketModel_TicketTitle").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        closeTicketModal();
                    }
                },
                error: function (response) {
                    hideSpinner("#btn_Ticket_save");
                    notify("error", "Error", response.message);
                }
            });
        }

    }
}

function GetTicketList() {
    BindSkeleton('line', $('#ticketTable').parent());
    let url = window.location.href;
    let locationTerm = '';
    if (url.toUpperCase().includes('FRONTDESK')) {
        locationTerm = 'Frontdesk';
    }
    else if (url.toUpperCase().includes('HOUSEKEEPING')) {
        locationTerm = 'Housekeeping';
    }
    else if (url.toUpperCase().includes('BACKOFFICE')) {
        locationTerm = 'Accounting';
    }

    input = {
        Location_Term: locationTerm,
        PageNum: 1,
        PageSize: 1000
    };
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${getBaseURL()}/Ticket/GetHKPTicketList`,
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
                RemoveSkeleton($('#ticketTable').parent());
                $("#ticketTable").empty();
                if (data.data.length > 0) {
                    for (key in data.data) {
                        var ActionToAppend = '';
                        var statusAction = '';
                        if (data.data[key].priority_Term == 'High') {
                            ActionToAppend = '<p data-toggle="tooltip" data-placement="top" title="' + data.data[key].ticketTitle + '" class = "label_font_redcolor cursor_pointer" onclick="openTicketModel(\'' + data.data[key].ticketID + '\',\'' + false + '\')">' + data.data[key].ticketTitle + '</p>';
                        }
                        else if (data.data[key].priority_Term == 'Medium') {
                            ActionToAppend = '<p data-toggle="tooltip" data-placement="top" title="' + data.data[key].ticketTitle + '" class = "label_font_orengecolor cursor_pointer" onclick="openTicketModel(\'' + data.data[key].ticketID + '\',\'' + false + '\')">' + data.data[key].ticketTitle + '</p>';
                        }
                        else if (data.data[key].priority_Term == 'Low') {
                            ActionToAppend = '<p data-toggle="tooltip" data-placement="top" title="' + data.data[key].ticketTitle + '" class = "label_font_bluecolor cursor_pointer" onclick="openTicketModel(\'' + data.data[key].ticketID + '\',\'' + false + '\')">' + data.data[key].ticketTitle + '</p>';
                        }

                        if (data.data[key].ticketStatus_Term.toUpperCase() == 'OPEN') {
                            statusAction = '<a class = "label_font_redcolor cursor_pointer" onclick="openTicketStatusModel(\'' + data.data[key].ticketID + '\')"><i class="fas fa-circle mx-2"></i> <p class="m-0">' + data.data[key].ticketStatus_Term + '</p></a>';
                        }
                        else if (data.data[key].ticketStatus_Term.toUpperCase() == 'INPROGRESS') {
                            statusAction = '<a class = "label_font_yellowcolor cursor_pointer" onclick="openTicketStatusModel(\'' + data.data[key].ticketID + '\')"><i class="fas fa-circle mx-2 inprogress-label"></i> <p class="m-0">' + data.data[key].ticketStatus_Term + '</p></a>';
                        }
                        else if (data.data[key].ticketStatus_Term.toUpperCase() == 'CLOSED') {
                            statusAction = '<a class = "label_font_greencolor cursor_pointer" onclick="openTicketStatusModel(\'' + data.data[key].ticketID + '\')"><i class="fas fa-circle mx-2"></i> <p class="m-0">' + data.data[key].ticketStatus_Term + '</p></a>';
                        }
                        //ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openTicketModel(\'' + data.data[key].ticketID + '\',\'' + false + '\')"></a>';
                        var tr = '<tr><td><div class="row m-0">';
                        tr += '<div class="col-12 d-flex align-items-center justify-content-between mb-3 ticker-label">' + ActionToAppend + '<label class="m-0"><span><b>' + statusAction + '</b></span></label></div>';
                        tr += '<div class="col-8 pr-2 text-left"><span>By <b>' + data.data[key].ticketBy_Term + '</b></span><span> | For <b>' + data.data[key].issueRelatedType_Term + '</b></span></div>';
                        tr += '<div class="col-4 pl-2 text-right"><span><b> <i class="fas fa-door-open"></i> ' + data.data[key].roomNo + ' </b></span></div>';
                        //tr += '<div class="col-6 pl-2 text-right">For <span><b>' + data.data[key].issueRelatedType_Term +'</b></span></div>';
                        //tr += '<div class="col-3">Priority: ' + ActionToAppend + '</div>';
                        //tr += '<div class="col-6">' + ActionToAppend +'</div>';
                        tr += '</div></td></tr>';
                        //var tr = "<tr>";
                        //tr += "<td>" + data.data[key].ticketTitle + "</td>";
                        //tr += "<td>" + data.data[key].ticketBy_Term + "</td>";
                        //tr += "<td>" + data.data[key].issueRelatedType_Term + "</td>";
                        //tr += "<td>" + data.data[key].priority_Term+"</td>";
                        //tr += "<td>" + data.data[key].ticketStatus_Term + "</td>";
                        //tr += "<td>" + ActionToAppend + "</td>";
                        //tr += "<input type='hidden' id='assignId" + RowId + "' value='" + $("#TicketAssignTo").val() + "'>";
                        //tr += "<input type='hidden' id='ticketStartDate" + RowId + "' value='" + $("#startDate").val() + "'>";
                        //tr += "<input type='hidden' id='ticketEndDate" + RowId + "' value='" + $("#endDate").val() + "'>";
                        //tr += "<input type='hidden' id='ticketStatus" + RowId + "' value='Open'>";
                        //tr += "<input type='hidden' id='ticketType" + RowId + "' value='" + $("#assignType").val() + "'>";
                        //tr += "<input type='hidden' id='ticketRemarks" + RowId + "' value='" + $("#Remarks").val() + "'>";

                        $("#ticketTable").append(tr);
                    }
                }
            }
        },
        error: function (response) {
            RemoveSkeleton($('#ticketTable').parent());
            notify("error", "Error", response.message);
        }
    });
}

// For Ticket Status Change
function openTicketStatusModel(ticketId) {
    BindSkeleton('line', $('.table-responsive').parent());
    $.ajax({
        type: "POST",
        url: `/Ticket/TicketStatus?${$.param({ "ticketId": ticketId, "companyId": getCompanyID() })}`,
        processData: false,
        cache: false,
        success: function (data) {
            RemoveSkeleton($('.table-responsive').parent());

            $('#modalTicketStatus').html(data);
            $("#modalTicketStatus").modal({
                backdrop: 'static',
                keyboard: true,
                show: true
            });

            $('.datepicker').datepicker({
                format: getDateFormat(),
                todayHighlight: true,
                pickTime: false,
                weekStart: 0,
                startDate: '1d',
                multidate: false,
                autoclose: true,
                minDate: new Date()
            });
            $(".datepicker").datepicker("update", new Date());
            $("[data-convert-date]").each(function () {
                if ($(this).attr("data-convert-date") != "") {
                    $(this).text($.fn.datepicker.DPGlobal.formatDate(new Date($(this).attr("data-convert-date")), getDateFormat(), "en"))
                }
            });
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            return false;
        }
    });
}

function closeTicketStatusModal() {
    $('#modalTicketStatus').html('');
    $("#modalTicketStatus").modal('hide');
}

function fnShowHideVerified() {
    if ($('#verifiedYes').prop('checked')) {
        $('#ticketModel_IsVarified').val(true);
        $('#divVerified').removeClass('hide');
    }
    else {
        $('#ticketModel_IsVarified').val(false);
        $('#ticketModel_VarifiedBy').val('');
        $('#ticketModel_VarifiedOn').val('');
        $('#ticketModel_VarifyNote').val('');
        $('#divVerified').addClass('hide');
    }
}

function UpdateTicketStatus() {
    if ($('#verifiedYes').prop('checked')) {
        if ($('#ticketModel_VarifiedBy').val() == '' || $('#ticketModel_VarifiedOn').val() == '' || $('#ticketModel_VarifyNote').val() == '') {
            notify("error", "Error", "Please Fill All Verified Value");
            return false;
        }
    }
    if ($('#ticketModel_TicketStatus_Term').val() == '') {
        notify("error", "Error", "Please Select any Status");
        return false;
    }
    showSwitchDashboardSpinner("#btn_Status_save");
    let input = $("#ticketStatusForm").serialize();
    $.ajax({
        type: "POST",
        url: `${getBaseURL()}/Ticket/UpdateTicketStatus`,
        data: input,
        contentType: "application/x-www-form-urlencoded; charset=UTF-8",
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            notify("success", "Success", data.message);
            hideSpinner("#btn_Status_save");
            closeTicketStatusModal();
            GetTicketList();
        },
        error: function (err) {
            hideSpinner("#btn_Status_save");
            notify("error", "Error", err.message);
            return false;
        }
    });
}

// For Main Ticket List
function GetStatusTicketList() {
    BindSkeleton('line', $('#ticketListTable').parent());
    let url = window.location.href;
    let locationTerm = '';
    if (url.toUpperCase().includes('FRONTDESK')) {
        locationTerm = 'Frontdesk';
    }
    else if (url.toUpperCase().includes('HOUSEKEEPING')) {
        locationTerm = 'Housekeeping';
    }
    else if (url.toUpperCase().includes('BACKOFFICE')) {
        locationTerm = 'Accounting';
    }

    input = {
        Status_Term: $('#ddlTicketStatus').val(),
        Location_Term: locationTerm,
        PageNum: 1,
        PageSize: 1000
    };
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${getBaseURL()}/Ticket/GetHKPTicketList`,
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
                $('#ticketListTable').DataTable().clear().destroy();
                RemoveSkeleton($('#ticketListTable').parent());
                if (data.data.length > 0) {
                    $('#ticketListTable').DataTable({
                        data: data.data,
                        columns: [
                            {
                                "data": "ticketTitle", 
                                "render": function (data, type, row, full, meta) {
                                    var Action = '<a href="javascript:" onclick="openTicketModel(\'' + row.ticketID + '\',\'' + false + '\')">' + data + '</a>';
                                    return Action;
                                }
                            },
                            { "data": "ticketBy_Term" },
                            {
                                "data": "issueRelatedType_Term",
                            },
                            {
                                "data": "priority_Term",
                            },
                            {
                                "data": "ticketStatus_Term",
                                "render": function (data, type, row, full, meta) {
                                    var Action = '<a href="javascript:" onclick="openTicketStatusModel(\'' + row.ticketID + '\')">' + data + '</a>';
                                    return Action;
                                }

                            },
                            {
                                "data": "roomNo",
                            }
                        ],
                        retrieve: true,
                        bAutoWidth: true,
                        responsive: true,
                        searching: false,
                        bLengthChange: false,
                    });
                    
                }
            }
        },
        error: function (response) {
            RemoveSkeleton($('#ticketListTable').parent());
            notify("error", "Error", response.message);
        }
    });
}
function fnClearTicketSearch() {
    $("#ddlTicketStatus").val("");
    GetStatusTicketList();
}