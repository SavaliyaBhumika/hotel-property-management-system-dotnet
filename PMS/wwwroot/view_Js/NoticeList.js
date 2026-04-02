$('.datetimepicker').datetimepicker({
    format: getDateFormat(),
    todayHighlight: true,
    weekStart: 0,
    autoclose: true,
    multidate: false,
    minView: 2,
    pickTime: false,
});

function fnClearSearch() {
    $("#ddlNoticeType").val("");
    $("#ddlNoticeStatus").val("");
    $("#txtRoomNo").val("");
    $("#txtReservationNo").val("");
    $("#txtDate").val("");
    NoticeList();
}

function NoticeList() {
    let data = {
        NoticeType_Term: $("#ddlNoticeType").val(),
        Status_Term: $("#ddlNoticeStatus").val() == '' ? 'Open' : $("#ddlNoticeStatus").val(),
        RoomNo: $("#txtRoomNo").val(),
        ReservationNo: $("#txtReservationNo").val(),
        DateOfIssue: $("#txtDate").val()
    };

    $("#NoticeListTable").DataTable({
        "processing": false,
        "serverSide": true,
        "orderMulti": false,
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        "dom": "rtip",
        "order": [[0, "desc"]],
        "ajax": {
            "url": `${getBaseURL()}/Member/GetNoticeList`,
            "type": "POST",
            'data': data,
            "datatype": "json",
            "headers": {
                'Authorization': 'Bearer ' + getToken()
            },
            "beforeSend": function () {
                BindSkeleton('line', $("#NoticeListTable").parent());
                $("#NoticeListTable").parent().addClass("min-height-for-table-with-actionmenu");
            },
            "error": function () {
                $("#NoticeListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#NoticeListTable").parent());
            },
            "dataFilter": function (data) {
                $("#NoticeListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#NoticeListTable").parent());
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
                "data": "NoticeType_Term", "name": "NoticeType_Term",
            },
            {
                "data": "ReservationNo", "name": "ReservationNo",
            },
            {
                "data": "MemberName", "name": "MemberName",
            },
            {
                "data": "RoomNo", "name": "RoomNo", "className": "fw-boldest"
            },
            {
                "data": "DateOfIssue", "name": "DateOfIssue",
                "render": function (data, type, row, meta) {
                    return $.fn.datepicker.DPGlobal.formatDate(new Date(data.split("T")[0]), getDateFormat(), "en");
                }
            },
            {
                "data": "RoomTypeName", "name": "RoomTypeName",
            },
            { "data": "Status_Term", "name": "Status_Term" },
            {
                "data": "ActionDate", "name": "ActionDate",
                "render": function (data, type, row, meta) {
                    return $.fn.datepicker.DPGlobal.formatDate(new Date(data.split("T")[0]), getDateFormat(), "en");
                }
            },
            {
                "data": "Note", "name": "Note",
                "render": function (data, type, row, meta) {

                    var Note = "";
                    if (data == null) {
                        Note = "";
                    }
                    else {
                        var Note = '<div class="cursor-pointer notice_note_tooltip" data-placement="bottom" data-toggle="tooltip" data-html="true" title="' + data + '">' + data + '</div>';
                        $("[data-toggle='tooltip']").tooltip();
                    }
                    return Note;
                }

            },
            {
                "data": "ResMemberNoticeID",
                "name": "ResMemberNoticeID",
                "className": "text-align-right",
                "render": function (data, type, row, full, meta) {
                    var Action = '<div class="dropdown dropleft show">';
                    Action += '<a class="btn action-dropdown-btn p-0" href="javascript:;" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                    Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                    Action += '</a>';
                    Action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                    if (row.Status_Term == 'Open') {
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="openNoticeModal(\'' + data + '\',\'' + false + '\')">Edit</a></li>';
                        Action += '</ul>';
                    }
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;"  id="itemObject_' + full.row + '" data-itemObject=' + JSON.stringify(row) + ' onclick="DeleteNotice( event  ,\'' + data + '\',\'' + row.MemberName + '\',\'' + row.ReservationNo + '\',\'' + row.NoticeType_Term + '\',\'' + full.row + '\')">Delete</a></li>';
                    Action += '</ul>';
                    Action += '</div>';
                    Action += '</div>';
                    return Action;
                }
            }
        ],
        'columnDefs': [
            { "orderable": false, "targets": -1 }
        ]
    });
}

NoticeList();

function openNoticeModal(resMemberNoticeID, isNew) {
    BindSkeleton('line', $("#NoticeListTable").parent());
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'PropertyId': gePropertyID(),
        'ResMemberNoticeID': resMemberNoticeID,
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/Member/NoticeDetails',
        data: data,
        success: function (data) {
            $('#NoticeModal').html(data);
            $("#NoticeModal").modal('show');
            $("#frmNotice").removeData('validator');
            $("#frmNotice").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmNotice");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            $('.datepicker').datepicker({
                format: `${getDateFormat()}`,
                todayHighlight: true,
                weekStart: 0,
                autoclose: true,
                multidate: false,
            });

            $('.datepicker').datepicker()
                .on('changeDate', function (e) {
                    let date = new Date(e.date);
                    //if (date.getDate() == 1) {
                    let ActionDate = new Date(date.getFullYear(), date.getMonth() + 1, date.getDate());
                    let currentActionDate = $.fn.datepicker.DPGlobal.formatDate(new Date(ActionDate), getDateFormat(), "en")
                    $("#ActionDate").text(currentActionDate)
                    $("#Notice_ActionDate").val(currentActionDate)
                    //}
                    //else {
                    //    let ActionDate = new Date(date.getFullYear(), date.getMonth() + 2, 2);
                    //    let currentActionDate = $.fn.datepicker.DPGlobal.formatDate(new Date(ActionDate), getDateFormat(), "en")
                    //    $("#ActionDate").text(currentActionDate)
                    //    $("#Notice_ActionDate").val(currentActionDate)
                    //}
                });
            if ($("#Notice_ResMemberNoticeID").val() != "") {
                let DateOfIssue = $("#Notice_DateOfIssue").val();
                let daIssue = new Date(DateOfIssue);
                let currentDateOfIssue = new Date(daIssue.getFullYear(), daIssue.getMonth(), daIssue.getDate());
                $("#Notice_DateOfIssue").datepicker("update", currentDateOfIssue)

                //let acIssue = new Date(DateOfIssue);
                //if (daIssue.getDate() == 1) {
                let ActionDate = new Date(daIssue.getFullYear(), daIssue.getMonth() + 1, daIssue.getDate());
                let currentActionDate = $.fn.datepicker.DPGlobal.formatDate(new Date(ActionDate), getDateFormat(), "en")
                $("#ActionDate").text(currentActionDate)
                $("#Notice_ActionDate").val(currentActionDate)
                //}
                //else {
                //    let ActionDate = new Date(daIssue.getFullYear(), daIssue.getMonth() + 2, 2);
                //    let currentActionDate = $.fn.datepicker.DPGlobal.formatDate(new Date(ActionDate), getDateFormat(), "en")
                //    $("#ActionDate").text(currentActionDate)
                //    $("#Notice_ActionDate").val(currentActionDate)
                //}
            }
            else {
                let date = new Date();
                let DateOfIssue = new Date(date.getFullYear(), date.getMonth(), date.getDate());
                $("#Notice_DateOfIssue").datepicker("update", DateOfIssue)

                //if (date.getDate() == 1) {
                let ActionDate = new Date(date.getFullYear(), date.getMonth() + 1, date.getDate());
                let currentActionDate = $.fn.datepicker.DPGlobal.formatDate(new Date(ActionDate), getDateFormat(), "en")
                $("#ActionDate").text(currentActionDate)
                $("#Notice_ActionDate").val(currentActionDate)
                //}
                //else {
                //    let ActionDate = new Date(date.getFullYear(), date.getMonth() + 2, 2);
                //    let currentActionDate = $.fn.datepicker.DPGlobal.formatDate(new Date(ActionDate), getDateFormat(), "en")
                //    $("#ActionDate").text(currentActionDate)
                //    $("#Notice_ActionDate").val(currentActionDate)
                //}
            }

            RemoveSkeleton($("#NoticeListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#NoticeListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}


function closeNoticeModal() {
    $('#NoticeModal').html();
    $("#NoticeModal").modal('hide');
}

function submitNoticeModal() {
    let input = $("#frmNotice").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmNotice'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let noticeID = $("#Notice_ResMemberNoticeID").val();

    if ($("#frmNotice").valid()) {
        if (noticeID == null || noticeID == '') {
            BindSkeleton('line', $("#NoticeListTable").parent());
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Member/InsertNotice`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_notice_save");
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
                            AssociationType_Term: 'NOTICE',
                            OperationType_Term: 'INSERT',
                            EntityName: 'res_resmembernotice',
                            APIName: `${getBaseURL()}/Member/InsertNotice`,
                            MethodName: 'res_resmembernotice_Insert',
                            NewJSON: json,//JSON.stringify(input),
                            Narration: 'Notice ' + data.data + ' is Inserted'
                        }
                        actionLog(actionData);
                        closeNoticeModal();

                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#NoticeListTable").parent());
                        $('#NoticeListTable').DataTable().clear().destroy();
                        NoticeList();
                    }
                    else {
                        hideSpinner("#btn_notice_save");
                        RemoveSkeleton($("#NoticeListTable").parent());
                        notify("error", "Error", data.message);
                    }


                },
                error: function (err) {
                    hideSpinner("#btn_notice_save");
                    RemoveSkeleton($("#NoticeListTable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
        else {
            BindSkeleton('line', $("#NoticeListTable").parent());
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Member/UpdateNotice`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_notice_save");
                },
                success: function (data) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#Notice_ResMemberNoticeID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'NOTICE',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'res_resmembernotice',
                            APIName: `${getBaseURL()}/Member/UpdateNotice`,
                            MethodName: 'res_resmembernotice_Update',
                            NewJSON: json,//JSON.stringify(input),
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Notice ' + $("#Notice_ResMemberNoticeID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        closeNoticeModal();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#NoticeListTable").parent());
                        $('#NoticeListTable').DataTable().clear().destroy();
                        NoticeList();
                    }
                    else {
                        hideSpinner("#btn_notice_save");
                        RemoveSkeleton($("#NoticeListTable").parent());
                        notify("error", "Error", data.message);
                    }

                },
                error: function (err) {
                    hideSpinner("#btn_notice_save");
                    RemoveSkeleton($("#NoticeListTable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }

    }
}

function DeleteNotice(e, resMemberNoticeID, MemberName, ReservationNo, NoticeType, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b> RES#   " + ReservationNo + " " + NoticeType + "</b> Notice ?",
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
            if (resMemberNoticeID != null && resMemberNoticeID != undefined && resMemberNoticeID != "") {
                $.ajax({
                    type: "GET",
                    url: `${getBaseURL()}/Member/DeleteNotice?${$.param({ "resMemberNoticeID": resMemberNoticeID })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#NoticeListTable").parent());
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
                                    AssociationID: resMemberNoticeID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'NOTICE',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'res_resmembernotice',
                                    APIName: `${getBaseURL()}/Member/DeleteNotice`,
                                    MethodName: 'res_resmembernotice_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Notice ' + ReservationNo + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                RemoveSkeleton($("#NoticeListTable").parent());
                                $('#NoticeListTable').DataTable().clear().destroy();
                                NoticeList();
                            }
                            else {
                                RemoveSkeleton($("#NoticeListTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#NoticeListTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}