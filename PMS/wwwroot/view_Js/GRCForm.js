function checkInGuestList() {

    BindSkeleton('line', $('#grcFormListTable').parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        MemberID: null,
        MemberName: null,
        RoomNo: null,
        RoomType: null,
        ReservationNo: null,
        Status_Term: 'CheckIn'
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Member/CheckInMemberList`,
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
                RemoveSkeleton($('#grcFormListTable').parent());
                var dataArray = [];

                var IsExport = data.data.exportRole;

                if (data != null && data.data.list.length > 0) {
                    for (key in data.data.list) {
                        var Status = "";

                        Status += '<label class="status-label-alignment status-bg-img-' + data.data.list[key].Status_Term.replace(" ", "") + '" title = "' + data.data.list[key].Status_Term + '" ></label >';

                        var ArrivalDepartureDate = $.fn.datepicker.DPGlobal.formatDate(new Date(data.data.list[key].CheckInDate.split("T")[0]), getDateFormat(), "en") + " - " + $.fn.datepicker.DPGlobal.formatDate(new Date(data.data.list[key].CheckOutDate.split("T")[0]), getDateFormat(), "en");

                        var Action = '<a class="cursor-pointer" onclick="openModal(\'' + data.data.list[key].MemberID + '\',\'' + false + '\')">' + data.data.list[key].DisplayName + '</a>';
                        var GRCAction = '<img class="cursor-pointer" src="../../media/local-images/icons/grc-form.svg" title="GRC Form" onclick="fnCheckInMember(\'' + data.data.list[key].ReservationID + '\',\'' + data.data.list[key].MemberID + '\')"/>';

                        dataArray.push({
                            "Status": Status, "ReservationNo": data.data.list[key].ReservationNo, "MemberName": Action, "RoomNo": data.data.list[key].RoomNo,
                            "RoomTypeName": data.data.list[key].RoomTypeName, "CheckInDate": ArrivalDepartureDate, "NoOfStay": data.data.list[key].NoOfStay + " (" + data.data.list[key].StayType_Term.substr(0, 1) + ")", "ActionMenu": GRCAction
                        });
                    }
                }
                else {

                    $('#grcFormListTable').hide();
                    $('#grcFormListTable').DataTable({
                        paging: false,
                        searching: false,
                        ordering: false,
                        info: false,
                        retrieve: true,
                    });
                    $('#norecoadpage').removeClass('hide');

                }

                var grcTable = $('#grcFormListTable').DataTable({
                    dom: "Blfrtip",
                    buttons: [
                        {
                            extend: 'copy',
                            className: 'buttonsToHide',
                            exportOptions: {
                                columns: [1, 2, 3, 4, 5, 6]
                            }
                        },
                        {
                            extend: 'csv',
                            className: 'buttonsToHide',
                            exportOptions: {
                                columns: [1, 2, 3, 4, 5, 6]
                            }
                        },
                        {
                            extend: 'excel',
                            className: 'buttonsToHide',
                            exportOptions: {
                                columns: [1, 2, 3, 4, 5, 6]
                            }
                        },
                        {
                            extend: 'pdf',
                            className: 'buttonsToHide',
                            footer: true,
                            exportOptions: {
                                columns: [1, 2, 3, 4, 5, 6]
                            },
                            orientation: 'landscape'
                        },
                        {
                            extend: 'print',
                            className: 'buttonsToHide',
                            exportOptions: {
                                columns: [1, 2, 3, 4, 5, 6]
                            }
                        },
                    ],
                    data: dataArray,
                    columns: [
                        { "data": "Status" },
                        { "data": "ReservationNo" },
                        { "data": "MemberName" },
                        {
                            "data": "RoomNo",
                            "className": "fw-boldest"
                        },
                        { "data": "RoomTypeName" },
                        { "data": "CheckInDate" },
                        { "data": "NoOfStay" },
                        {
                            "data": "ActionMenu",
                            "className": "text-align-right"
                        }
                    ],
                    order: [[0, "desc"]],
                    columnDefs: [
                        { orderable: false, targets: -1 }
                    ],
                    retrieve: true
                });

                if (IsExport == false) {
                    grcTable.buttons('.buttonsToHide').nodes().addClass('visibility');
                }
                else {
                    grcTable.buttons('.buttonsToHide').nodes().removeClass('visibility');
                }
            }
            else {
                RemoveSkeleton($('#grcFormListTable').parent());
                notify("error", "Error", data.message);
            }
        },
        error: function (response) {
            notify("error", "Error", response.responseText);
            RemoveSkeleton($('#grcFormListTable').parent());
        }
    });
}

checkInGuestList();

function fnCheckInMember(resMemberId, memberID) {
    if (resMemberId != null && resMemberId != "" && memberID != null && memberID != "") {
        var base_url = window.location.origin;
        var url = base_url + `/frontdesk/CheckIn/PrintCheckInMember?${$.param({ "resMemberId": resMemberId, "memberID": memberID })}`;
        window.open(url, '_blank');
    }
}

function openModal(MemberId, isNew) {
    BindSkeleton('line', $("#grcFormListTable").parent());
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'MemberId': MemberId,
        'isNew': isNew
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

            RemoveSkeleton($("#grcFormListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#grcFormListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}