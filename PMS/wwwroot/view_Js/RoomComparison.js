const baseURL = getBaseURL();
const tokenvalue = getToken();

function RoomComparison() {

    BindSkeleton('line', $("#ktp_content1").parent());

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Widget/RoomComparision`,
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
                RemoveSkeleton($("#ktp_content1").parent());
                if (data != null && data.data != null) {
                    var dataArray = [];
                    let RawNo = Object.keys(data.data[0]);
                    var tableHeaders = "<thead><tr>";
                    $.each(RawNo, function (j, header) {
                        if (j <= 4) {
                            tableHeaders += "<th>" + header + "</th>";
                        }
                        else if (j > 13) {
                            tableHeaders += "<th>" + header + "</th>";
                        }
                    });

                    tableHeaders += "</tr></thead>"
                    $('#RoomTypeDatatable').append(tableHeaders)

                    var rawData = "<tbody>";
                    for (var i = 0; i < data.data.length; i++) {
                        rawData += "<tr>";
                        $.each(RawNo, function (j, header) {
                            if (j <= 4) {
                                rawData += "<td>" + data.data[i][header] + "</td>";
                            }
                            else if (j > 13) {
                                if (data.data[i][header] == 1) {
                                    rawData += "<td><img class='green-tick-icons' src ='data:image/png;base64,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' /></td>";
                                    //rawData += "<td><img class='green-tick-icons' src='/media/local-images/icons/tick-green-icon.png'/></td>";
                                    //rawData += "<td class='green-tick-icons'></td>";
                                }
                                else {
                                    rawData += "<td></td>";
                                }
                            }
                        });
                        rawData += "</tr>";
                    }
                    rawData += "</tbody>";
                    $('#RoomTypeDatatable').append(rawData)
                    
                    $('#RoomTypeDatatable').DataTable({
                        bFilter: false,
                        dom: "Blfrtip",
                        lengthChange: false,
                        pageLength: 100,
                        bPaginate: true,//Dont want paging 
                        ordering: false,
                        buttons: [
                            {
                                extend: 'csv',
                                className: 'csvButton',
                                exportOptions: {
                                    stripHtml: false,
                                }
                            },
                            {
                                extend: 'excel',
                                className: 'excelButton',
                                exportOptions: {
                                    stripHtml: false,
                                }
                            },
                            {
                                extend: 'pdf',
                                className: 'pdfButton',
                                footer: true,
                                exportOptions: {
                                    //stripHtml: false,
                                }
                            },
                            {
                                extend: 'print',
                                className: 'printButton',
                                orientation: 'landscape',
                                pageSize: 'LEGAL',
                                exportOptions: {
                                    stripHtml: false,
                                }
                            },
                        ],
                    });
                }
                else {
                    $('#RoomTypeDatatable').hide();
                    $('#norecoadpage').removeClass('hide');
                }
            }
            else {
                notify("error", "Error", data.message);
                RemoveSkeleton($("#ktp_content1").parent());
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#ktp_content1").parent());
        }
    });
}

