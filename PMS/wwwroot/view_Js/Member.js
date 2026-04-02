const baseURL = getBaseURL();
const tokenvalue = getToken();
let url = `${baseURL}/Member/GetMemberList`;

$(document).ready(function () {
    BindPageAllDll();
    fnMemberSearch();
});


function fnClearSearch() {
    $("#txtMemberName").val("");
    $("#txtContactNo").val("");
    $("#txtEmail").val("");
    $("#ddlGender").val("");
    $("#ddlStatus").val("CheckIn");
    fnMemberSearch();
}

function fnMemberSearch() {
    if ($("#ddlStatus").val() == '') {
        Status_Term = "CheckIn";
    } else {
        Status_Term = $("#ddlStatus").val();
    }
    let data = {
        SearchText: $("#txtMemberName").val(),
        MobileNo: $("#txtContactNo").val(),
        EMail: $("#txtEmail").val(),
        Gender_Term: $("#ddlGender").val(),
        Status_Term: Status_Term
    };

    var memberTable = $("#memberListTable").DataTable({
         "pageLength": 1000,
        "processing": false,
        "serverSide": true,
        "orderMulti": false,
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        //"dom": "rtip",
        "order": [[0, "desc"]],
        "bFilter": false,
        "dom": "Blfrtip",
        "lengthChange": false,
        "buttons": [
            {
                extend: 'copy',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7, 8]
                }
            },
            {
                extend: 'csv',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7, 8]
                }
            },
            {
                extend: 'excel',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7, 8]
                }
            },
            {
                extend: 'pdf',
                className: 'buttonsToHide',
                footer: true,
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7, 8]
                },
                orientation: 'landscape'
            },
            {
                extend: 'print',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7, 8]
                }
            },
        ],
        "ajax": {
            "url": url,
            "type": "POST",
            'data': data,
            "datatype": "json",
            "headers": {
                'Authorization': 'Bearer ' + tokenvalue
            },
            "beforeSend": function () {
                BindSkeleton('line', $("#memberListTable").parent());
                $("#memberListTable").parent().addClass("min-height-for-table-with-actionmenu");
            },
            "error": function () {
                $("#memberListTable").parent().addClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#memberListTable").parent());
            },
            "dataFilter": function (data) {
                $("#memberListTable").parent().addClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#memberListTable").parent());
                data = jQuery.parseJSON(data);
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                var TotalRecords = 0;
                var IsExport = data.data.exportRole;
                if (IsExport == false) {
                    memberTable.buttons('.buttonsToHide').nodes().addClass('hide');
                }
                else {
                    memberTable.buttons('.buttonsToHide').nodes().removeClass('hide');
                }

                if (data.data.list.length > 0) {
                    TotalRecords = data.data.list[0].TotalRecords;
                }
                var json = {
                    recordsTotal: TotalRecords,
                    recordsFiltered: TotalRecords,
                    data: data.data.list
                };
                return JSON.stringify(json);

            }
        },
        "columns": [
            { "data": "ReservationNo", "name": "ReservationNo" },
            { "data": "FirstName", "name": "FirstName" },
            { "data": "LastName", "name": "LastName" },
            { "data": "MobileNo", "name": "MobileNo" },
            { "data": "EMail", "name": "EMail" },
            { "data": "CompanyName", "name": "CompanyName" },
            {
                "data": "RoomTypeName", "name": "RoomTypeName",
                "render": function (data) {
                    var RoomTypeName = "";
                    if (data == null) {
                        RoomTypeName = "";
                    }
                    else {
                        RoomTypeName = data;
                    }
                    return RoomTypeName;
                }
            },
            {
                "data": "RoomNo", "name": "RoomNo",
                "className": "fw-boldest",
                "render": function (data) {
                    var RoomNo = "";
                    if (data == null) {
                        RoomNo = "";
                    }
                    else {
                        RoomNo = data;
                    }
                    return RoomNo;
                }
            },
            {
                "data": "TotalReservations",
                "name": "TotalReservations",
                "className": "text-align-center",
                "orderable": false,
                "render": function (data) {
                    var TotalReservations = "";
                    if (data == null) {
                        TotalReservations = 0;
                    }
                    else {
                        TotalReservations = data;
                    }
                    return TotalReservations;
                }
            },
            { "data": "MemberStatus", "name": "MemberStatus" },
            //{
            //    "data": "TotalStay",
            //    "name": "TotalStay",
            //    "className": "text-align-center",
            //    "orderable": false,
            //    "render": function (data) {
            //        var TotalStay = "";
            //        if (data == null) {
            //            TotalStay = 0;
            //        }
            //        else {
            //            TotalStay = data;
            //        }
            //        return TotalStay;
            //    }
            //},
            //{
            //    "data": "IsMobileAppUser",
            //    "name": "IsMobileAppUser",
            //    "className": "text-align-center",
            //    "orderable": false,
            //    "render": function (data) {
            //        var IsMobileAppUser = "";
            //        if (data > 0 && data != null) {
            //            IsMobileAppUser = '<img class="width-15px" src="../../media/local-images/icons/mobileicon.svg" />';
            //        }
            //        return IsMobileAppUser;
            //    }
            //},
            //{
            //    "data": "FN_IsForeignNational",
            //    "name": "FN_IsForeignNational",
            //    "className": "text-align-center",
            //    "orderable": false,
            //    "render": function (data) {
            //        var ForeignNational = "";
            //        if (data > 0 && data != null) {
            //            ForeignNational = '<img class="width-15px" src="../../media/local-images/icons/foreignnational.svg" />';
            //        }
            //        return ForeignNational;
            //    }
            //},
            //{
            //    "data": "BankDetail",
            //    "name": "BankDetail",
            //    "className": "text-align-center",
            //    "orderable": false,
            //    "render": function (data) {
            //        var BankDetail = "";
            //        if (data > 0 && data != null) {
            //            BankDetail = '<img class="width-10px" src="../../media/local-images/icons/inr-symbol.svg" />';
            //        }
            //        return BankDetail;
            //    }
            //},
            {
                "data": "MemberID",
                "name": "MemberID",
                "className": "text-align-center",
                "render": function (data, type, row, meta) {
                    var Action = '<div class="dropdown dropleft show">';
                    Action += '<a class="btn action-dropdown-btn p-0" href="javascript:;" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                    Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                    Action += '</a>';
                    Action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;" onclick="openModal(\'' + data + '\',\'' + false + '\')">Edit</a></li>';
                    Action += '</ul>';
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;" onclick="openHistoryModal(\'' + data + '\',\'' + row.FirstName + '\',\'' + row.LastName + '\',\'' + row.MobileNo + '\')">History</a></li>';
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


function openModal(MemberId, isNew) {
    BindSkeleton('line', $("#memberListTable").parent());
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
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
                $("#ShowMenu").addClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
                $("#ShowMenu").removeClass('hide');

            }
            RemoveSkeleton($("#memberListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#memberListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

// History Model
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


function BindPageAllDll() {
    $.ajax({
        type: "POST",
        data: JSON.stringify({
            CompanyID: getEncryptedCompanyID(),
            CategoryName: "Reservation Status",
            PageNum: 1,
            PageSize: 9999
        }),
        url: `${baseURL}/ProjectTerm/GetProjectTermDDL`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            for (key in data.data) {
                $("#ddlStatus").append("<option value='" + data.data[key].termName + "'>" + data.data[key].termName + "</option>");
            }
            $("#ddlStatus").val("CheckIn");
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

