const baseURL = getBaseURL();
const tokenvalue = getToken();
$(window).on('load', function () {
    HousekeepingLis();
});
function HousekeepingLis() {
    BindSkeleton('line', $("#HousekeepingListTable").parent());
    let data = {
        CompanyID: getCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 999
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Housekeeping/GetHousekeepingList`,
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
                RemoveSkeleton($("#HousekeepingListTable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                       
                        dataArray.push({ "DisplayName": data.data[key].DisplayName, "DepartmentName": data.data[key].DepartmentName, "MobileNo": data.data[key].MobileNo, "EMail": data.data[key].EMail});

                    }

                    $('#HousekeepingListTable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "DisplayName"},
                            { "data": "DepartmentName"},
                            { "data": "MobileNo"},
                            { "data": "EMail"},
                        ],
                        retrieve: true,
                    });
                }
                else {
                    $('#HousekeepingListTable').hide();
                    $('#norecoadpage').removeClass('hide');
                }
            }

        },
        error: function (response) {
            RemoveSkeleton($("#HousekeepingListTable").parent());
            notify("error", "Error", response.message);

        }
    });
}