const baseURL = getBaseURL();
const tokenvalue = getToken();
let date = new Date();
//let firstDate = new Date(date.getFullYear(), date.getMonth(), date.getDate());
//let lastDate = new Date(date.getFullYear(), date.getMonth() + 1, 0);

//$('.datetimepicker').datetimepicker({
//    format: getDateFormat(),
//    todayHighlight: true,
//    weekStart: 0,
//    autoclose: true,
//    multidate: false,
//    minView: 2,
//    pickTime: false,
//});

function fnClearSearch() {
    $("#txtStartDate").val("");
    $("#txtRoomNo").val("");
    $("#ddlRoomType").val("");
    BlockRoomList();
}

function BlockRoomList() {
    let data = {
        StartDate: $("#txtStartDate").val(),
        RoomNo: $("#txtRoomNo").val(),
        RoomTypeID: $("#ddlRoomType").val()
    };

    $("#blockRoomListTable").DataTable({
        "processing": false,
        "serverSide": true,
        "orderMulti": false,
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        "dom": "rtip",
        "order": [[0, "desc"]],
        "ajax": {
            "url": `${getBaseURL()}/Member/GetBlockRoomList`,
            "type": "POST",
            'data': data,
            "datatype": "json",
            "headers": {
                'Authorization': 'Bearer ' + getToken()
            },
            "beforeSend": function () {
                BindSkeleton('line', $("#blockRoomListTable").parent());
                $("#blockRoomListTable").parent().addClass("min-height-for-table-with-actionmenu");
            },
            "error": function () {
                $("#blockRoomListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#blockRoomListTable").parent());
            },
            "dataFilter": function (data) {
                $("#blockRoomListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#blockRoomListTable").parent());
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
            {
                "data": "RoomTypeName", "name": "RoomTypeName",
            },
            { "data": "RoomNo", "name": "RoomNo", "className": "fw-boldest" },
            {
                "data": "StartDate", "name": "StartDate",
                "render": function (data, type, row, meta) {
                    return $.fn.datepicker.DPGlobal.formatDate(new Date(data.split("T")[0]), getDateFormat(), "en") + " - " + $.fn.datepicker.DPGlobal.formatDate(new Date(row.EndDate.split("T")[0]), getDateFormat(), "en");
                }
            },
            { "data": "CausesOfBlock", "name": "CausesOfBlock"},
            {
                "data": "BlockRoomID", "name": "BlockRoomID", "render": function (data, type, row,full, meta) {
                    var Action = '<div class="dropdown dropleft show">';
                    Action += '<a class="btn action-dropdown-btn p-0" href="javascript:;" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                    Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                    Action += '</a>';
                    Action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;" onclick="openModal(\'' + data + '\',\'' + false + '\')">Edit</a></li>';
                    Action += '</ul>';
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;"  id="itemObject_' + full.row + '" data-itemObject=' + JSON.stringify(row) + ' onclick="DeleteBlockRoom( event  ,\'' + data + '\',\'' + row.RoomTypeName + '\',\'' + row.RoomNo + '\',\'' + full.row + '\')">Delete</a></li>';
                    Action += '</ul>';
                    Action += '</div>';
                    Action += '</div>';
                    return Action;
                }
            }
        ],
        'columnDefs': [
            {
                'targets': [4],
                'orderable': false,
                "className": "text-align-center",
            }
            
        ]

    });
}

BlockRoomList();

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

BindPageAllDll();

function DeleteBlockRoom(e, BlockRoomID, RoomTypeName, RoomNo, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b> Room#  " + RoomNo + "</b>" +" "+ "?",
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
            if (BlockRoomID != null && BlockRoomID != undefined && BlockRoomID != "") {
                $.ajax({
                    type: "GET",
                    url: `${getBaseURL()}/Member/DeleteBlockRoom?${$.param({ "BlockRoomID": BlockRoomID })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#blockRoomListTable").parent());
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
                                    AssociationID: BlockRoomID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'BLOCK ROOM',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'pro_blockedrooms',
                                    APIName: `${getBaseURL()}/Member/DeleteBlockRoom`,
                                    MethodName: 'pro_blockedrooms_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Block Room ' + RoomNo + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                RemoveSkeleton($("#blockRoomListTable").parent());
                                $('#blockRoomListTable').DataTable().clear().destroy();
                                BlockRoomList();
                            }
                            else {
                                RemoveSkeleton($("#blockRoomListTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#blockRoomListTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function openModal(BlockRoomId, isNew) {
    BindSkeleton('line', $("#blockRoomListTable").parent());
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'BlockRoomId': BlockRoomId,
        'isNew': isNew,
        'data': getToken()
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/Member/BlockRoomDetails',
        data: data,
        success: function (data) {
            $('#blockRoomModal').html(data);
            $("#blockRoomModal").modal('show');
            $("#frmBlockRoom").removeData('validator');
            $("#frmBlockRoom").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmBlockRoom");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }

            let userName = getUserDisplayName();
            $("#BlockRoom_BlockedBy").val(userName);


            if ($("#BlockRoom_BlockRoomID").val() === "") {
                firstDate = new Date(date.getFullYear(), date.getMonth(), date.getDate());
                lastDate = new Date(date.getFullYear(), date.getMonth() + 1, 1);

                $("#BlockRoom_StartDate").val(firstDate.toISOString());
                $("#BlockRoom_EndDate").val(lastDate.toISOString());
            }
            else {
                firstDate = $("#BlockRoom_StartDate").val();
                lastDate = $("#BlockRoom_EndDate").val();

            }

            $('#dateRangePicker').daterangepicker({
                "showDropdowns": true,
                ranges: {
                    'Today': [moment(), moment()],
                    'Yesterday': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
                    'Last 7 Days': [moment().subtract(6, 'days'), moment()],
                    'Last 30 Days': [moment().subtract(29, 'days'), moment()],
                    'This Month': [moment().startOf('month'), moment().endOf('month')],
                    'Last Month': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')]
                },
                "alwaysShowCalendars": true,
                "startDate": firstDate,
                "endDate": lastDate,
                "cancelClass": "btn-secondary"
            }, function (start, end, label) {
                console.log('New date range selected: ' + start.format('YYYY-MM-DD') + ' to ' + end.format('YYYY-MM-DD') + ' (predefined range: ' + label + ')');
                firstDate = new Date(start).toISOString();
                lastDate = new Date(end).toISOString();
                $("#BlockRoom_StartDate").val(firstDate);
                $("#BlockRoom_EndDate").val(lastDate);
            });

            RemoveSkeleton($("#blockRoomListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#blockRoomListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function submitBlockRoomModal() {
    $('#BlockRoom_ParentRoomID').val($('#BlockRoom_RoomID').val());
    let input = $("#frmBlockRoom").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmBlockRoom'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let blockRoomID = $("#BlockRoom_BlockRoomID").val();

    if ($("#frmBlockRoom").valid()) {
        if (blockRoomID == null || blockRoomID == '') {
            BindSkeleton('line', $("#blockRoomListTable").parent());
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Member/InsertBlockRoom`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_block_room_save");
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
                            AssociationType_Term: 'BLOCK ROOM',
                            OperationType_Term: 'INSERT',
                            EntityName: 'pro_blockedrooms',
                            APIName: `${getBaseURL()}/Member/InsertBlockRoom`,
                            MethodName: 'pro_blockedrooms_Insert',
                            NewJSON: json,//JSON.stringify(input),
                            Narration: 'Block Room ' + data.data + ' is Inserted'
                        }
                        actionLog(actionData);
                        closeBlockRoomModal();

                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#blockRoomListTable").parent());
                        $('#blockRoomListTable').DataTable().clear().destroy();
                        BlockRoomList();
                    }
                    else {
                        hideSpinner("#btn_block_room_save");
                        RemoveSkeleton($("#blockRoomListTable").parent());
                        notify("error", "Error", data.message);
                    }


                },
                error: function (err) {
                    hideSpinner("#btn_block_room_save");
                    RemoveSkeleton($("#blockRoomListTable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
        else {
            BindSkeleton('line', $("#blockRoomListTable").parent());
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Member/UpdateBlockRoom`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_block_room_save");
                },
                success: function (data) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#BlockRoom_BlockRoomID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'BLOCK ROOM',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'pro_blockedrooms',
                            APIName: `${getBaseURL()}/Member/UpdateBlockRoom`,
                            MethodName: 'pro_blockedrooms_Update',
                            NewJSON: json,//JSON.stringify(input),
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Block Room ' + $("#BlockRoom_BlockRoomID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        closeBlockRoomModal();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#blockRoomListTable").parent());
                        $('#blockRoomListTable').DataTable().clear().destroy();
                        BlockRoomList();
                    }
                    else {
                        hideSpinner("#btn_block_room_save");
                        RemoveSkeleton($("#blockRoomListTable").parent());
                        notify("error", "Error", data.message);
                    }

                },
                error: function (err) {
                    hideSpinner("#btn_block_room_save");
                    RemoveSkeleton($("#blockRoomListTable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }

    }
}

function closeBlockRoomModal() {
    $('#blockRoomModal').html('');
    $("#blockRoomModal").modal('hide');
}

function selectRoomType() {
    fnGetRoomType();
}

function fnGetRoomType() {
    $("#BlockRoom_RoomID").empty();
    $("#BlockRoom_RoomID").append("<option value=''>Room No</option>");
    if ($("#BlockRoom_RoomTypeID").val() !== "" && $("#BlockRoom_RoomTypeID").val() !== "") {
        //let RoomTypeID = $("#BlockRoom_RoomTypeID").val();

        let input = {
            CompanyID: getCompanyID(),
            PropertyID: gePropertyID(),
            RoomTypeID: $("#BlockRoom_RoomTypeID").val(),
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
                        var dataArray = data.data.filter(x => x.roomID == x.refRoomID);
                        debugger
                        for (key in dataArray) {
                            $("#BlockRoom_RoomID").append("<option value='" + dataArray[key].roomID + "'>" + dataArray[key].displayRoomNo + "</option>");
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

function fnBlockRoom() {
    window.location.href = "/frontdesk/member/blockroomlist";
}


