let RowId = 0;
$('.datetimepicker').datetimepicker({
    format: getDateFormat(),
    todayHighlight: true,
    weekStart: 0,
    autoclose: true,
    multidate: false,
    minView: 2,
    pickTime: false,
});

$(window).on('load', function () {
    $("#laundry_DateOfLaundry").datetimepicker("update", new Date($("#laundry_DateOfLaundry").val()))
    $("#laundry_DateOfReturn").datetimepicker("update", new Date($("#laundry_DateOfReturn").val()))

    $("#qty").val(1);

    $("#amount").keyup(function (event) {
        if (event.which != 8 && isNaN(event.key)) {
            event.preventDefault(); //stop character from entering input
        }
        else {
            let amount = $("#amount").val();
            let itemId = $("#itemId").val();
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Common/GetItemTax?${$.param({ "itemId": itemId, "amount": amount })}`,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                success: function (data) {
                    $("#tax").val(data.data);
                },
                error: function (response) {
                    //notify("error", "Error", response.message);
                }
            });
        }
    });
})

function getTax() {
    $("#amount").val($("#itemId").find(':selected').attr('amount'));
    $("#tax").val($("#itemId").find(':selected').attr('tax'));
}

function addNewRecord() {
    if ($("#amount").val() == '' || $("#qty").val() == '' || $("#itemId").val() == '') {
        notify("error", "Error", "Please Fill Value");
        return false;
    }
    if ($("#amount").val() == 0) {
        notify("error", "Error", "Amount Shuld not be Zero");
        $("#amount").focus();
        return false;
    }
    else if ($("#qty").val() <= 0) {
        notify("error", "Error", "Qty Value is Greater Than 0");
        $("#qty").focus();
        return false;
    }
    else {
        let sum = parseInt($("#amount").val()) + parseInt($("#tax").val());
        let total = parseInt(sum) * parseInt($("#qty").val());
        let ActionToAppend = '';
        ActionToAppend += '<a id="delete" class="btn table-btns table-delete-button"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/

        let newRaw = '';
        newRaw += '<tbody><tr><td class="hide" id="itemId' + RowId + '">' + $("#itemId").val() + '</td><td id="itemName' + RowId + '">' + $("#itemId").find(':selected').attr('itemName') + '</td><td id="amount' + RowId + '"> ' + $("#amount").val() + '</td><td id="tax' + RowId + '">' + $("#tax").val() + '</td><td id="qty' + RowId + '">' + $("#qty").val() + '</td><td id="total' + RowId + '">' + total + '</td><td> ' + ActionToAppend + ' </td></tr></tbody>';
        $("#tblrateservices").append(newRaw);
        RowId = RowId + 1;
        var old = parseInt(($("#total").text() == '') ? 0 : $("#total").text());
        $("#total").text(parseInt(old) + parseInt(total));

        $("#amount").val('');
        $("#tax").val('');
        $("#qty").val(1);
        $("#itemId").val('');
    }

    $("#tblrateservices").on("click", ".table-delete-button", function () {
        let totalvalue = $(this).closest("tr").find("td:nth-child(6)").text();
        var existingvalue = $("#total").text();
        $("#total").text(parseInt(existingvalue) - parseInt(totalvalue));
        $(this).closest("tr").remove();

    });
}

function cancelLaundryForm() {
    window.location.href = "/housekeeping/Laundry/List";
}