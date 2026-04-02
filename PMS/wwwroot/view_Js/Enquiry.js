const baseURL = getBaseURL();
const tokenvalue = getToken();
let url = `${baseURL}/Reservation/GetEnquiryList`;

$("#aAddNewRoomEnquiry").attr("href", $("#aAddNewRoomEnquiry").attr("href") + "?data=" + tokenvalue);

$('.datetimepicker').datetimepicker({
    format: getDateFormat(),
    todayHighlight: true,
    weekStart: 0,
    autoclose: true,
    multidate: false,
    minView: 2,
    pickTime: false,
});

function fnAdvSearch() {
    $(".advserach").toggle();
}

function fnClearSearch() {
    $("#txtMemberName").val("");
    $("#txtEnquiryNo").val("");
    $("#txtCheckInDate").val("");
    $("#txtCheckOutDate1").val("");
    $("#ddlRoomType").val("");
    fnEnquirySearch();
}

function fnEnquirySearch() {
    $(".advserach").hide();
    let data = {
        MemberName: $("#txtMemberName").val(),
        InquiryNo: $("#txtEnquiryNo").val(),
        CheckInDate: $("#txtCheckInDate").val(),
        CheckOutDate: $("#txtCheckOutDate1").val(),
        RoomTypeID: $("#ddlRoomType").val()
    };

    var enquiryTable = $("#roomEnquiryListTable").DataTable({
        "processing": false,
        //"language": {
        //    "processing": "<div class='skeleton-post'><div class='skeleton-line'></div><div class='skeleton-line'></div><div class='skeleton-line'></div><div class='skeleton-line'></div></div>"
        //},
        "serverSide": true,
        "orderMulti": false,
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        // "dom": "rtip",
        "order": [[0, "desc"]],
        "bFilter": false,
        "dom": "Blfrtip",
        "lengthChange": false,
        "buttons": [
            {
                extend: 'copy',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4]
                }
            },
            {
                extend: 'csv',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4]
                }
            },
            {
                extend: 'excel',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4]
                }
            },
            {
                extend: 'pdf',
                className: "buttonsToHide",
                footer: true,
                exportOptions: {
                    columns: [0, 1, 2, 3, 4]
                },
                orientation: 'landscape'
            },
            {
                extend: 'print',
                className: 'buttonsToHide',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4]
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
                BindSkeleton('line', $("#roomEnquiryListTable").parent());
                $("#roomEnquiryListTable").parent().addClass("min-height-for-table-with-actionmenu");
            },
            "error": function () {
                $("#roomEnquiryListTable").parent().addClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#roomEnquiryListTable").parent());
            },
            "dataFilter": function (data) {
                $("#roomEnquiryListTable").parent().addClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#roomEnquiryListTable").parent());
                data = jQuery.parseJSON(data);
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                var TotalRecords = 0;
                var IsExport = data.data.exportRole;
                
                if (IsExport == false) {
                    enquiryTable.buttons('.buttonsToHide').nodes().addClass('hide');
                }
                else {
                    enquiryTable.buttons('.buttonsToHide').nodes().removeClass('hide');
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
            { "data": "InquiryNo", "name": "InquiryNo" },
            { "data": "MemberName", "name": "MemberName" },
            { "data": "RoomTypeName", "name": "RoomTypeName" },
            {
                "data": "CheckInDate", "name": "CheckInDate",
                "render": function (data, type, row, meta) {
                    return $.fn.datepicker.DPGlobal.formatDate(new Date(data.split("T")[0]), getDateFormat(), "en") + " - " + $.fn.datepicker.DPGlobal.formatDate(new Date(row.CheckOutDate.split("T")[0]), getDateFormat(), "en");
                }
            },
            {
                "data": "SalesType_Term", "name": "SalesType_Term",
                "render": function (data) {
                    var SalesType_Term = "";
                    if (data == null) {
                        SalesType_Term = "";
                    }
                    else {
                        SalesType_Term = data;
                    }
                    return SalesType_Term;
                }
            },
            {
                "data": "EnquiryID",
                "name": "EnquiryID",
                "className": "text-align-center",
                "render": function (data, type, row, meta) {
                    var Action = '<div class="dropdown dropleft show">';
                    Action += '<a class="btn action-dropdown-btn p-0" href="javascript:;" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                    Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                    Action += '</a>';
                    Action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                    Action += '<ul>';
                    Action += '<li><a href="/frontdesk/Reservation/EnquiryDetails?id=' + data + '&data=' + tokenvalue + '">Edit</a></li>';
                    Action += '</ul>';
                    if (row.ReservationID == "") {
                        Action += '<ul>';
                        Action += '<li><a href="/frontdesk/Reservation/Details?eid=' + data + '&data=' + tokenvalue + '">Go For Reservation</a></li>';
                        Action += '</ul>';
                    }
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

fnEnquirySearch();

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