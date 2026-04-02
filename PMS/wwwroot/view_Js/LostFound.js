function fnClearSearch() {
    $("#txtItemName").val(""),
        $("#ddlItemType").val(""),
        $("#txtColorName").val(""),
        $("#txtLostAt").val(""),
        $("#txtFoundAt").val(""),
        LostFoundList();
}

function LostFoundList() {
    let data = {
        ItemName: $("#txtItemName").val(),
        ItemType_Term: $("#ddlItemType").val(),
        ColorOfItem_Term: $("#txtColorName").val(),
        WhereLost: $("#txtLostAt").val(),
        WhereFound: $("#txtFoundAt").val(),
    };

    $("#LostFoundListTable").DataTable({
        "processing": false,
        "serverSide": true,
        "orderMulti": false,
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        "dom": "rtip",
        "order": [[0, "desc"]],
        "ajax": {
            "url": `${getBaseURL()}/LostFound/GetLostFoundList`,
            "type": "POST",
            'data': data,
            "datatype": "json",
            "headers": {
                'Authorization': 'Bearer ' + getToken()
            },
            "beforeSend": function () {
                BindSkeleton('line', $("#LostFoundListTable").parent());
                $("#LostFoundListTable").parent().addClass("min-height-for-table-with-actionmenu");
            },
            "error": function () {
                $("#LostFoundListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#LostFoundListTable").parent());
            },
            "dataFilter": function (data) {
                $("#LostFoundListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#LostFoundListTable").parent());
                data = jQuery.parseJSON(data);
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                var TotalRecords = 0;
                if (data.data.length > 0) {
                    TotalRecords = data.data[0].TotalRecords;
                }
                var json = {
                    recordsTotal: TotalRecords,
                    recordsFiltered: TotalRecords,
                    data: data.data
                };
                return JSON.stringify(json);
            }
        },
        "columns": [
            { "data": "ItemName", "name": "ItemName" },
            { "data": "ItemType_Term", "name": "ItemType_Term" },
            { "data": "ColorOfItem_Term", "name": "ColorOfItem_Term" },
            {
                "data": "ReportedOn", "name": "ReportedOn",
                "render": function (data) {
                    var ReportedOn = "";
                    if (data == null) {
                        ReportedOn = "";
                    }
                    else {
                        ReportedOn = $.fn.datepicker.DPGlobal.formatDate(new Date(data.split("T")[0]), getDateFormat(), "en");
                    }
                    return ReportedOn;
                }
            },
            {
                "data": "WhereLost", "name": "WhereLost",
                "render": function (data) {
                    var WhereLost = "";
                    if (data == null) {
                        WhereLost = "";
                    }
                    else {
                        WhereLost = data;
                    }
                    return WhereLost;
                }
            },
            {
                "data": "WhereFound", "name": "WhereFound",
                 "render": function (data) {
                     var WhereFound = "";
                    if (data == null) {
                        WhereFound = "";
                    }
                    else {
                        WhereFound = data;
                    }
                     return WhereFound;
                }
            },
            { "data": "Status_Term", "name": "Status_Term" },
            {
                "data": "LostFoundID", "name": "LostFoundID",
                "render": function (data, type, row, full, meta) {
                    var Action = '<div class="dropdown dropleft show">';
                    Action += '<a class="btn action-dropdown-btn p-0" href="javascript:;" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                    Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                    Action += '</a>';
                    Action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;" onclick="openLostFoundModal(\'' + data + '\',\'' + false + '\')">Edit</a></li>';
                    Action += '</ul>';
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;"  id="itemObject_' + full.row + '" data-itemObject=' + JSON.stringify(row) + ' onclick="DeleteLostFound( event  ,\'' + data + '\',\'' + row.ItemName + '\',\'' + row.ItemType_Term + '\',\'' + full.row + '\')">Delete</a></li>';
                    Action += '</ul>';
                    Action += '</div>';
                    Action += '</div>';
                    return Action;
                }
            }
        ],
        'columnDefs': [
            {
                'targets': [7],
                'orderable': false,
                "className": "text-align-right",
            }

        ]
    });
}

LostFoundList();

function openLostFoundModal(LostFoundID, isNew) {
    BindSkeleton('line', $("#LostFoundListTable").parent());
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'PropertyId': gePropertyID(),
        'LostFoundId': LostFoundID,
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: '/housekeeping/LostFound/LostFoundDetails',
        data: data,
        success: function (data) {
            $('#LostFoundModal').html(data);
            $("#LostFoundModal").modal('show');
            $("#frmLostFound").removeData('validator');
            $("#frmLostFound").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmLostFound");


            $('.datepicker').datepicker({
                format: `${getDateFormat()}`,
                todayHighlight: true,
                weekStart: 0,
                autoclose: true,
                multidate: false,
            });

            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }

            if ($("#LostFound_LostFoundID").val() != "") {
                let ReportedOn = $("#LostFound_ReportedOn").val();
                let currentDateOfIssue = new Date(new Date(ReportedOn).getFullYear(), new Date(ReportedOn).getMonth(), new Date(ReportedOn).getDate());
                $("#LostFound_ReportedOn").datepicker("update", currentDateOfIssue)

                let ResolvedOn = $("#LostFound_ResolvedOn").val();
                let ResolvedOnDate = new Date(new Date(ResolvedOn).getFullYear(), new Date(ResolvedOn).getMonth(), new Date(ResolvedOn).getDate());
                $("#LostFound_ResolvedOn").datepicker("update", ResolvedOnDate)

            }
            else {
                var date = new Date();
                date = new Date(date.getFullYear(), date.getMonth(), date.getDate());
                $("#LostFound_ReportedOn").datepicker("update", date);
                $("#LostFound_ResolvedOn").datepicker("update", date);
            }
            RemoveSkeleton($("#LostFoundListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#LostFoundListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeLostFoundModal() {
    $('#LostFoundModal').html('');
    $("#LostFoundModal").modal('hide');
}

function submitLostFoundModal() {
    if ($("#LostFound_WhoLost").val() === "" && $("#LostFound_LostContactNo").val() === "" && $("#LostFound_WhereLost").val() === "" && $("#LostFound_WhoFound").val() === "" && $("#LostFound_FoundContactNo").val() === "" && $("#LostFound_WhereFound").val() === "") {
        notify("error", "Error", "Please Fill value for Lost OR Found Item");
        return false;
    }
    else if ($("#LostFound_WhoLost").val() !== "" && ($("#LostFound_WhoFound").val() === "")) {
        if ($("#LostFound_LostContactNo").val() === "" || $("#LostFound_WhereLost").val() === "") {
            notify("error", "Error", "Please Fill value for Lost Item");
            return false;
        }
        else if ($("#LostFound_FoundContactNo").val() !== "" || $("#LostFound_WhereFound").val() !== "") {
            notify("error", "Error", "Please Fill value for Found Item");
            return false;
        }
    }
    else if ($("#LostFound_WhoFound").val() !== "" && ($("#LostFound_WhoLost").val() === "")) {
        if ($("#LostFound_FoundContactNo").val() === "" && $("#LostFound_WhereFound").val() === "") {
            notify("error", "Error", "Please Fill value for Found Item");
            return false;
        }
        else if ($("#LostFound_LostContactNo").val() !== "" || $("#LostFound_WhereLost").val() !== "") {
            notify("error", "Error", "Please Fill value for Lost Item");
            return false;
        }
    }
    else if ($("#LostFound_WhoFound").val() !== "" && ($("#LostFound_WhoLost").val() !== "")) {
        if ($("#LostFound_LostContactNo").val() === "" || $("#LostFound_WhereLost").val() === "" || $("#LostFound_FoundContactNo").val() === "" || $("#LostFound_WhereFound").val() === "") {
            notify("error", "Error", "Please Fill value for Lost and Found Item");
            return false;
        }
    }
    else if ($("#LostFound_WhoFound").val() === "" && ($("#LostFound_WhoLost").val() === "")) {
        notify("error", "Error", "Please Fill value for Lost OR Found Item");
        return false;
    }


    let input = $("#frmLostFound").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmLostFound'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let lostFoundID = $("#LostFound_LostFoundID").val();

    if ($("#frmLostFound").valid()) {
        if (lostFoundID == null || lostFoundID == '') {
            BindSkeleton('line', $("#LostFoundListTable").parent());
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/LostFound/InsertLostFound`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_lost_found_save");
                },
                success: function (data) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: data.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'LOST FOUND',
                            OperationType_Term: 'INSERT',
                            EntityName: 'hkp_lostandfound',
                            APIName: `${getBaseURL()}/LostFound/InsertLostFound`,
                            MethodName: 'hkp_lostandfound_Insert',
                            NewJSON: json,//JSON.stringify(input),
                            Narration: 'LOST FOUND ' + data.data + ' is Inserted'
                        }
                        actionLog(actionData);
                        closeLostFoundModal();

                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#LostFoundListTable").parent());
                        $('#LostFoundListTable').DataTable().clear().destroy();
                        LostFoundList();
                    }
                    else {
                        hideSpinner("#btn_lost_found_save");
                        RemoveSkeleton($("#LostFoundListTable").parent());
                        notify("error", "Error", data.message);
                    }


                },
                error: function (err) {
                    hideSpinner("#btn_lost_found_save");
                    RemoveSkeleton($("#LostFoundListTable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
        else {
            BindSkeleton('line', $("#LostFoundListTable").parent());
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/LostFound/UpdateLostFound`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_lost_found_save");
                },
                success: function (data) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#LostFound_LostFoundID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'LOST FOUND',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'hkp_lostandfound',
                            APIName: `${getBaseURL()}/LostFound/UpdateLostFound`,
                            MethodName: 'hkp_lostandfound_Update',
                            NewJSON: json,//JSON.stringify(input),
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'LOST FOUND ' + $("#LostFound_LostFoundID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        closeLostFoundModal();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#LostFoundListTable").parent());
                        $('#LostFoundListTable').DataTable().clear().destroy();
                        LostFoundList();
                    }
                    else {
                        hideSpinner("#btn_lost_found_save");
                        RemoveSkeleton($("#LostFoundListTable").parent());
                        notify("error", "Error", data.message);
                    }

                },
                error: function (err) {
                    hideSpinner("#btn_lost_found_save");
                    RemoveSkeleton($("#LostFoundListTable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }

    }
}


function DeleteLostFound(e, LostFoundID, ItemName, ItemType_Term, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete <b>" + ItemName + "</b> Item ?",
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
            if (LostFoundID != null && LostFoundID != undefined && LostFoundID != "") {
                $.ajax({
                    type: "GET",
                    url: `${getBaseURL()}/LostFound/DeleteLostFound?${$.param({ "LostFoundID": LostFoundID })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        BindSkeleton('line', $("#LostFoundListTable").parent());
                    },
                    headers: {
                        'Authorization': 'Bearer ' + getToken()
                    },
                    success: function (res) {
                        if (res.statusCode == 401) {
                            UnAuthorized();
                        }
                        else {
                            if (res.success) {
                                notify("success", "Success", res.message);
                                let actionLogData = {
                                    CompanyID: getEncryptedCompanyID(),
                                    PropertyID: gePropertyID(),
                                    AssociationID: LostFoundID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'LOST FOUND',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'hkp_lostandfound',
                                    APIName: `${getBaseURL()}/LostFound/DeleteLostFound`,
                                    MethodName: 'hkp_lostandfound_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Lost Found ' + ItemName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                RemoveSkeleton($("#LostFoundListTable").parent());
                                $('#LostFoundListTable').DataTable().clear().destroy();
                                LostFoundList();
                            }
                            else {
                                RemoveSkeleton($("#LostFoundListTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#LostFoundListTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}



