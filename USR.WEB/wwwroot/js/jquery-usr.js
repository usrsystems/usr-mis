function showLoader() {
    $('.ajax-loader').fadeIn();
}

function hideLoader() {
    $('.ajax-loader').fadeOut();
}


var ajaxError = function (object) {
    console.log("An error has occured processing your request.");
    hideLoader();
};
var ajaxAlways = function (object) {
    hideLoader();
};
function indexByKeyValue(arraytosearch, key, valuetosearch) {
    for (var i = 0; i < arraytosearch.length; i++) {
        if (arraytosearch[i][key] == valuetosearch) {
            return i;
        }
    }
    return null;
}


$(window).on("load", function () {

    $(".date-picker").flatpickr({
        allowInput: true,
        format: 'YYYY/MM/DD',
        useCurrent: false
    });
    var today = new Date().toISOString().split('T')[0];
    $('.date-future').flatpickr({
        format: 'YYYY/MM/DD',
        useCurrent: false,
        minDate: today
    });
    $('.date-past').flatpickr({
        format: 'YYYY/MM/DD',
        useCurrent: false,
        maxDate: today
    });
    $(".date-picker-icon").click(function (e) {
        e.target.siblings(".date-picker").click();
    });

});