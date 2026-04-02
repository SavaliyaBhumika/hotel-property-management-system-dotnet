const baseURL = getBaseURL();
const tokenvalue = getToken();

function AccountLedger() {

    BindSkeleton('line', $("#AccountLedgerDatatable").parent());
    let date = new Date();
    let startDate = new Date().toISOString();
    let endDate = new Date().toISOString();

    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        StartDate: startDate,
        EndDate: endDate
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/BackOfficeReport/AccountLedgerReport`,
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
                RemoveSkeleton($("#AccountLedgerDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {
                        var date = "";
                        var datetopass = "";
                        let isBookno = false;
                        if (data.data[key].entryDate != null)
                            datetopass = $.fn.datepicker.DPGlobal.formatDate(new Date(data.data[key].entryDate), getDateFormat(), "en");//moment(data.data[key].entryDate).format("DD/MM/YYYY");
                        date = datetopass
                        if (key > 0) {
                            isBookno = dataArray.some(c => c.bookNo == data.data[key].bookNo);
                        }

                        dataArray.push({
                            "propertyName": data.data[key].propertyName, "bookNo": data.data[key].bookNo, "displayPropertyName": (isBookno) ? '' : data.data[key].propertyName, "displayBookNo": (isBookno) ? '' : data.data[key].bookNo, "entryDate": (isBookno) ? '' : date, "narration": (isBookno) ? '' : data.data[key].narration,
                            "accountName": data.data[key].accountName, "db": (data.data[key].db == 0) ? '' : data.data[key].db
                            //, "NEW": NEW
                            , "cr": (data.data[key].cr == 0) ? '' : data.data[key].cr
                        });
                    }
                    $('#AccountLedgerDatatable').DataTable({
                        bFilter: false,
                        dom: "Blfrtip",
                        lengthChange: false,
                        pageLength: 100,
                        //bPaginate: false,//Dont want paging 
                        buttons: [
                            {
                                extend: 'copy',
                                className: 'copyButton',
                            },
                            {
                                extend: 'csv',
                                className: 'csvButton',
                                exportOptions: {
                                    columns: [1, 2, 3, 4, 5]
                                }
                            },
                            {
                                extend: 'excel',
                                className: 'excelButton',
                            },
                            {
                                extend: 'pdf',
                                className: 'pdfButton',
                                footer: true,
                            },
                            {
                                extend: 'print',
                                className: 'printButton',
                            },
                        ],
                        data: dataArray,
                        columns: [
                            { "data": "displayPropertyName" },
                            { "data": "displayBookNo" },
                            { "data": "entryDate" },
                            {
                                "data": "narration",
                                "className": "width-60px"
                            },
                            { "data": "accountName" },
                            {
                                "data": "db",
                                "className": "text-align-right",
                                render: $.fn.dataTable.render.number('', '.', 2, '')
                            },
                            {
                                "data": "cr",
                                "className": "text-align-right",
                                render: $.fn.dataTable.render.number('', '.', 2, '')
                            }
                        ],
                        order: [[2, 'asc'], [1, 'asc']],
                        ordering: false,
                        rowGroup: {
                            dataSrc: ['propertyName', 'bookNo']
                        },

                        retrieve: true,
                    });
                }
                else {
                    $('#AccountLedgerDatatable').hide();
                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'AccountLedgerReport',
                    OperationType_Term: 'SELECT',
                    EntityName: 'rpt_ACCLedgerReport',
                    APIName: `${baseURL}/BackOfficeReport/AccountLedgerReport`,
                    MethodName: 'rpt_ACCLedgerReport',
                    Narration: 'Get Account Ledger Report'
                }
                actionLog(actionLogData);
            }
            else {
                notify("error", "Error", data.message);
                RemoveSkeleton($("#AccountLedgerDatatable").parent());
            }

        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#AccountLedgerDatatable").parent());
            $('#AccountLedgerDatatable').hide();
            $('#norecoadpage').removeClass('hide');
        }
    });
}

function GetSearchRecord() {
    $('#AccountLedgerDatatable').DataTable().clear().destroy();
    BindSkeleton('line', $("#AccountLedgerDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        ReservationID: $("#ReservationID").val(),
        CounterID: $("#CounterID").val(),
        AcctID: $("#AcctID").val(),
        UserID: $("#UserID").val(),
        FolioID: $("#FolioID").val(),
        ItemID: $("#ItemID").val(),
        StartDate: new Date(firstDate).toISOString(),//firstDate.toISOString(),
        EndDate: new Date(lastDate).toISOString()
    }
    
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/BackOfficeReport/AccountLedgerReport`,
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

                $('#AccountLedgerDatatable').show();

                $('#norecoadpage').addClass('hide');
                RemoveSkeleton($("#AccountLedgerDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {
                        var date = "";
                        var datetopass = "";
                        let isBookno = false;
                        if (data.data[key].entryDate != null)
                            datetopass = $.fn.datepicker.DPGlobal.formatDate(new Date(data.data[key].entryDate), getDateFormat(), "en");//moment(data.data[key].entryDate).format("DD/MM/YYYY");
                        date = datetopass
                        if (key > 0) {
                            isBookno = dataArray.some(c => c.bookNo == data.data[key].bookNo);
                        }

                        dataArray.push({
                            "propertyName": data.data[key].propertyName, "bookNo": data.data[key].bookNo, "displayPropertyName": (isBookno) ? '' : data.data[key].propertyName, "displayBookNo": (isBookno) ? '' : data.data[key].bookNo, "entryDate": (isBookno) ? '' : date, "narration": (isBookno) ? '' : data.data[key].narration,
                            "accountName": data.data[key].accountName, "db": (data.data[key].db == 0) ? '' : data.data[key].db
                            //, "NEW": NEW
                            , "cr": (data.data[key].cr == 0) ? '' : data.data[key].cr
                        });
                    }
                    $('#AccountLedgerDatatable').DataTable({

                        bFilter: false,
                        dom: "Blfrtip",
                        lengthChange: false,
                        pageLength: 100,
                        //bPaginate: false,//Dont want paging 
                        buttons: [
                            {
                                extend: 'copy',
                                className: 'copyButton',
                            },
                            {
                                extend: 'csv',
                                className: 'csvButton',
                                exportOptions: {
                                    columns: [1, 2, 3, 4, 5]
                                }
                            },
                            {
                                extend: 'excel',
                                className: 'excelButton',
                            },
                            {
                                extend: 'pdf',
                                className: 'pdfButton',
                                footer: true,
                            },
                            {
                                extend: 'print',
                                className: 'printButton',
                            },
                        ],
                        data: dataArray,
                        columns: [
                            { "data": "displayPropertyName" },
                            { "data": "displayBookNo" },
                            { "data": "entryDate" },
                            {
                                "data": "narration",
                                "className": "width-60px"
                            },
                            { "data": "accountName" },
                            {
                                "data": "db",
                                "className": "text-align-right",
                                render: $.fn.dataTable.render.number('', '.', 2, '')
                            },
                            {
                                "data": "cr",
                                "className": "text-align-right",
                                render: $.fn.dataTable.render.number('', '.', 2, '')
                            }
                        ],
                        order: [[2, 'asc'], [1, 'asc']],
                        ordering: false,
                        rowGroup: {
                            dataSrc: ['propertyName', 'bookNo']
                        },
                        retrieve: true,
                    });
                }
                else {
                    $('#AccountLedgerDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                //hideLoader();
                //notify("success", "Success", data.message);
                RemoveSkeleton($("#AccountLedgerDatatable").parent());
            }
            else {
                //hideLoader();
                RemoveSkeleton($("#AccountLedgerDatatable").parent());
                notify("error", "Error", data.message);
                $('#AccountLedgerDatatable').hide();
                $('#norecoadpage').removeClass('hide');
            }
        },
        error: function (err) {
            //hideLoader();
            RemoveSkeleton($("#AccountLedgerDatatable").parent());
            notify("error", "Error", err.message);
            $('#AccountLedgerDatatable').hide();
            $('#norecoadpage').removeClass('hide');
        }
    });
}

function TrialBalance() {

    BindSkeleton('line', $("#TrialBalanceDatatable").parent());
    let CompanyID = getEncryptedCompanyID();

    $.ajax({
        type: "GET",
        url: `${baseURL}/BackOfficeReport/TrialBalanceReport?${$.param({ "CompanyId": CompanyID })}`,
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

                RemoveSkeleton($("#TrialBalanceDatatable").parent());
                if (data != null && data.data.length > 0) {
                    $('#TrialBalanceDatatable').DataTable({
                        data: data.data,
                        columns: [
                            { "data": "accountCode" },
                            { "data": "accountName" },
                            {
                                "data": "debit",
                                "className": "text-align-right",
                                render: $.fn.dataTable.render.number('', '.', 2, '')
                            },
                            {
                                "data": "credit",
                                "className": "text-align-right",
                                render: $.fn.dataTable.render.number('', '.', 2, '')
                            }
                        ],
                        retrieve: true,
                        rowGroup: {
                            dataSrc: ['group', 'subGroup']
                        },
                        bInfo: false, //Dont display info e.g. "Showing 1 to 4 of 4 entries"
                        paging: false,//Dont want paging                
                        bPaginate: false,//Dont want paging   
                        ordering: false,
                        orderMulti: false,
                        footer: true,
                        footerCallback: function (tfoot, data, start, end, display) {

                            var api = this.api();
                            nb_cols = api.columns().nodes().length;
                            var j = 2;
                            while (j < nb_cols) {
                                var pageTotal = api
                                    .column(j)
                                    .data()
                                    .reduce(function (a, b) {
                                        return Number(Number(a) + Number(b)).toFixed(2);
                                    }, 0);
                                // Update footer
                                $(api.column(j).footer()).html(pageTotal);
                                j++;
                            }
                        }
                    });

                    $("#TrialBalanceDatatable tr");
                    //$("#TrialBalanceDatatable tr").removeClass("even");
                }
                else {
                    $('#TrialBalanceDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'TrialBalanceReport',
                    OperationType_Term: 'SELECT',
                    EntityName: 'rpt_AccTrialBalanceReport',
                    APIName: `${baseURL}/BackOfficeReport/TrialBalanceReport`,
                    MethodName: 'rpt_AccTrialBalanceReport',
                    Narration: 'Get Trail Balance Report'
                }
                actionLog(actionLogData);
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#TrialBalanceDatatable").parent());
        }
    });
}

function FillDropdown() {
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: $("#PropertyID").val(),
        StartDate: new Date(firstDate).toISOString(),//firstDate.toISOString(),
        EndDate: new Date(lastDate).toISOString()
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/BackOfficeReport/AccountLedgerReportDDL`,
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
                $('#CounterID').html("");
                $('#ItemID').html("");
                $('#ReservationID').html("");
                $('#FolioID').html("");
                $('#CounterID').append(`<option value="">Select Counter</option>`);
                $('#ItemID').append(`<option value="">Select Item</option>`);
                $('#ReservationID').append(`<option value="">Select Reservation</option>`);
                $('#FolioID').append(`<option value="">Select Folio</option>`);
                $.each(data.data.counterList, function (index, item) {
                    $('#CounterID').append(`<option value="${data.data.counterList[index].value}">
                                                                       ${data.data.counterList[index].text}
                                                                  </option>`);
                });

                $.each(data.data.itemList, function (index, item) {
                    $('#ItemID').append(`<option value="${data.data.itemList[index].value}">
                                                                       ${data.data.itemList[index].text}
                                                                  </option>`);
                });
                $.each(data.data.reservationList, function (index, item) {
                    $('#ReservationID').append(`<option value="${data.data.reservationList[index].value}">
                                                                       ${data.data.reservationList[index].text}
                                                                  </option>`);
                });
                $.each(data.data.folioList, function (index, item) {
                    $('#FolioID').append(`<option value="${data.data.folioList[index].value}">
                                                                       ${data.data.folioList[index].text}
                                                                  </option>`);
                });

                $('#CounterID').prop("disabled", false);
                $('#ReservationID').prop("disabled", false);
                $('#FolioID').prop("disabled", false);
                $('#ItemID').prop("disabled", false);
            }
            else {
                //hideLoader();
                RemoveSkeleton($("#AccountLedgerDatatable").parent());
                notify("error", "Error", data.message);
            }
        },
        error: function (err) {
            //hideLoader();
            RemoveSkeleton($("#AccountLedgerDatatable").parent());
            notify("error", "Error", err.message);

        }
    });
}