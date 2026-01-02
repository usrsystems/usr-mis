/** ==========================================================================================

  Project :   Altech - Responsive Multi-purpose HTML5 Template
  Version :   Bootstrap 4.1.1
  Author :    Themetechmount

========================================================================================== */

/** ===============preloader
1. Preloader
2. TopSearch
3. Fixed-header
4. Menu
5. Number rotator
6. Enables menu toggle
7. Skillbar
8. Tab
9. Accordion
10. Isotope
11. Prettyphoto
12. owlCarousel

    .. Services slide
    .. Team slide
    .. Testimonial slide2
    .. Blog slide
    .. Clients-slide
    .. Portfolio-slide
    .. Testimonial slide
    .. Portfolio-img-slide
    .. Clients-slide2

13. Back to top

 =============== */



(function ($) {

    'use strict'

    $('.ajax-loader').hide();
    $('.modal-link').fadeIn();
    /*------------------------------------------------------------------------------*/
    /* Preloader
    /*------------------------------------------------------------------------------*/
    // makes sure the whole site is loaded
    $(window).on("load", function () {
        // will first fade out the loading animation
        $("#preloader").fadeOut();
        // will fade out the whole DIV that covers the website.
        $("#status").fadeOut(9000);
    })


    /*------------------------------------------------------------------------------*/
    /* TopSearch
    /*------------------------------------------------------------------------------*/


    jQuery(".ttm-header-search-link a").addClass('sclose');

    jQuery(".ttm-header-search-link a").on('click', function (event) {

        jQuery(".field.searchform-s").focus();

        if (jQuery('.ttm-header-search-link a').hasClass('sclose')) {
            jQuery(".ttm-header-search-link a i").removeClass('ti-search').addClass('ti-close');
            jQuery(this).removeClass('sclose').addClass('open');
            jQuery(".ttm-search-overlay").addClass('st-show');
        } else {
            jQuery(this).removeClass('open').addClass('sclose');
            jQuery(".ttm-header-search-link a i").removeClass('ti-close').addClass('ti-search');
            jQuery(".ttm-search-overlay").removeClass('st-show');
        }
        event.preventDefault();
    });


    /*------------------------------------------------------------------------------*/
    /* Fixed-header
    /*------------------------------------------------------------------------------*/





    /*------------------------------------------------------------------------------*/
    /* Menu
    /*------------------------------------------------------------------------------*/

    $('ul li:has(ul)').addClass('has-submenu');
    $('ul li ul').addClass('sub-menu');


    $("ul.dropdown li").on({

        mouseover: function () {
            $(this).addClass("hover");
        },
        mouseout: function () {
            $(this).removeClass("hover");
        },

    });

    var $menu = $('#menu'), $menulink = $('#menu-toggle-form'), $menuTrigger = $('.has-submenu > a');
    $menulink.on('click', function (e) {

        $menulink.toggleClass('active');
        $menu.toggleClass('active');
    });

    $menuTrigger.on('click', function (e) {
        e.preventDefault();
        var t = $(this);
        t.toggleClass('active').next('ul').toggleClass('active');
    });

    $('ul li:has(ul)');


    /*------------------------------------------------------------------------------*/
    /* Animation on scroll: Number rotator
    /*------------------------------------------------------------------------------*/

    $("[data-appear-animation]").each(function () {
        var self = $(this);
        var animation = self.data("appear-animation");
        var delay = (self.data("appear-animation-delay") ? self.data("appear-animation-delay") : 0);

        if ($(window).width() > 959) {
            self.html('0');
            self.waypoint(function (direction) {
                if (!self.hasClass('completed')) {
                    var from = self.data('from');
                    var to = self.data('to');
                    var interval = self.data('interval');
                    self.numinate({
                        format: '%counter%',
                        from: from,
                        to: to,
                        runningInterval: 2000,
                        stepUnit: interval,
                        onComplete: function (elem) {
                            self.addClass('completed');
                        }
                    });
                }
            }, { offset: '85%' });
        } else {
            if (animation == 'animateWidth') {
                self.css('width', self.data("width"));
            }
        }
    });


    /*------------------------------------------------------------------------------*/
    /* Skillbar
    /*------------------------------------------------------------------------------*/

    $('.ttm-progress-bar').each(function () {
        $(this).find('.progress-bar').width(0);
    });

    $('.ttm-progress-bar').each(function () {

        $(this).find('.progress-bar').animate({
            width: $(this).attr('data-percent')
        }, 2000);
    });

    // Part of the code responsible for loading percentages:

    $('.progress-bar-percent[data-percentage]').each(function () {

        var progress = $(this);
        var percentage = Math.ceil($(this).attr('data-percentage'));

        $({ countNum: 0 }).animate({ countNum: percentage }, {
            duration: 2000,
            easing: 'linear',
            step: function () {
                // What todo on every count
                var pct = '';
                if (percentage == 0) {
                    pct = Math.floor(this.countNum) + '%';
                } else {
                    pct = Math.floor(this.countNum + 1) + '%';
                }
                progress.text(pct);
            }
        });
    });


    /*------------------------------------------------------------------------------*/
    /* Tab
    /*------------------------------------------------------------------------------*/

    $('.ttm-tabs').each(function () {
        $(this).children('.content-tab').children().hide();
        $(this).children('.content-tab').children().first().show();
        $(this).find('.tabs').children('li').on('click', function (e) {
            var liActive = $(this).index(),
                contentActive = $(this).siblings().removeClass('active').parents('.ttm-tabs').children('.content-tab').children().eq(liActive);
            contentActive.addClass('active').fadeIn('slow');
            contentActive.siblings().removeClass('active');
            $(this).addClass('active').parents('.ttm-tabs').children('.content-tab').children().eq(liActive).siblings().hide();
            e.preventDefault();
        });
    });


    /*------------------------------------------------------------------------------*/
    /* Accordion
    /*------------------------------------------------------------------------------*/

    /*https://www.antimath.info/jquery/quick-and-simple-jquery-accordion/*/
    $(".accordion").each(function () {

        var allPanels = $('.toggle').children(".toggle-content").hide();
        $('.toggle').children(".toggle-content").eq(1).slideDown("easeOutExpo");
        $('.toggle').children(".toggle-title").children("a").eq(1).addClass("active");

        $('.toggle').children(".toggle-title").children("a").on('click', function () {
            var current = $(this).parent().next(".toggle-content");
            $(".toggle-title > a").removeClass("active");
            $(this).addClass("active");
            allPanels.not(current).slideUp("easeInExpo");
            $(this).parent().next().slideDown("easeOutExpo");
            return false;
        });

    });


    /*------------------------------------------------------------------------------*/
    /* Isotope
    /*------------------------------------------------------------------------------*/

    $(window).on('load', function () {

        var $container = $('#isotopeContainer');

        // filter items when filter link is clicked
        $('#filters a').on('click', function () {
            var selector = $(this).attr('data-filter');
            $container.isotope({ filter: selector });
            return false;
        });

        var $optionSets = $('#filters li'),
            $optionLinks = $optionSets.find('a');

        $optionLinks.on('click', function () {
            var $this = $(this);
            // don't proceed if already selected
            if ($this.hasClass('selected')) {
                return false;
            }
            var $optionSet = $this.parents('#filters');
            $optionSet.find('.selected').removeClass('selected');
            $this.addClass('selected');

            // make option object dynamically, i.e. { filter: '.my-filter-class' }
            var options = {},
                key = $optionSet.attr('data-option-key'),
                value = $this.attr('data-option-value');
            // parse 'false' as false boolean
            value = value === 'false' ? false : value;
            options[key] = value;
            if (key === 'layoutMode' && typeof changeLayoutMode === 'function') {
                // changes in layout modes need extra logic
                changeLayoutMode($this, options)
            } else {
                // otherwise, apply new options
                $container.isotope(options);
            }

            return false;
        });
    });




    jQuery(document).ready(function ($) {
        if (jQuery('body').hasClass('ttm-one-page-site')) {
            var sections = jQuery('.ttm-row'),
                nav = jQuery('.ttm-header-wrap, .menu'),
                nav_height = jQuery('#site-navigation').data('sticky-height') - 1;

            jQuery(window).on('scroll', function () {
                if (jQuery('body').scrollTop() < 5) {
                    nav.find('a').parent().removeClass('active');
                }
                var cur_pos = jQuery(this).scrollTop();
                sections.each(function () {
                    var top = jQuery(this).offset().top - (nav_height + 1),
                        bottom = top + jQuery(this).outerHeight();
                    if (cur_pos >= top && cur_pos <= bottom) {
                        if (typeof jQuery(this) != 'undefined' && typeof jQuery(this).attr('id') != 'undefined' && jQuery(this).attr('id') != '') {
                            var mainThis = jQuery(this);
                            nav.find('a').removeClass('active');
                            jQuery(this).addClass('active');
                            var arr = mainThis.attr('id');

                            // Applying active class
                            nav.find('a').parent().removeClass('active');
                            nav.find('a').each(function () {
                                var menuAttr = jQuery(this).attr('href').split('#')[1];
                                if (menuAttr == arr) {
                                    jQuery(this).parent().addClass('active');
                                }
                            })
                        }
                    }
                });
                //}
            });

            nav.find('a').on('click', function () {
                var $el = jQuery(this),
                    id = $el.attr('href');
                var arr = id.split('#')[1];
                jQuery('html, body').animate({
                    scrollTop: jQuery('#' + arr).offset().top - nav_height
                }, 500);
                return false;
            });

        }

    }); // END of  document.ready


    /*------------------------------------------------------------------------------*/
    /* Back to top
    /*------------------------------------------------------------------------------*/

    // ===== Scroll to Top ====
    jQuery('#totop').hide();
    jQuery(window).scroll(function () {
        "use strict";
        if (jQuery(this).scrollTop() >= 100) {        // If page is scrolled more than 50px
            jQuery('#totop').fadeIn(200);    // Fade in the arrow
            jQuery('#totop').addClass('top-visible');
        } else {
            jQuery('#totop').fadeOut(200);   // Else fade out the arrow
            jQuery('#totop').removeClass('top-visible');
        }
    });
    jQuery('#totop').on('click', function () {      // When arrow is clicked
        jQuery('body,html').animate({
            scrollTop: 0                       // Scroll to top of body
        }, 500);
        return false;
    });


    $(function () {

    });
})(jQuery);


$(document).ready(function () {
    $('.ajax-loader').hide();
    $('.modal-link').fadeIn();

    $("form:not(.form-paginated):not(.form-filter)").off('submit').on("submit",
        function (e) {
            $(this).validate();
            if ($(this).valid()) {
                $('.btn-success').prop('disabled', 'disabled');
                $('.ajax-loader-next').show();
            } else {
                return false;
            }
        });


    $("body").on("submit", '.modal form',
        function (e) {
            $(this).validate();
            if ($(this).valid()) {
                $('.btn-success,.btn-primary').prop('disabled', 'disabled');
                $('.ajax-loader-next').show();
            } else {
                return false;
            }
        });
    if ($(window).width() < 767) {
        $('body').removeClass('nav-sm');
        $('body').addClass('nav-md');
        $('.ajax-loader').hide();
    } else {
        $('body').addClass('nav-sm');
        $('body').removeClass('nav-md');
    }
    setTimeout(function () {
        $('.col-md-3.left_col').height($('.main_container').height());
    }, 1000);

    $('.lnk-modal').fadeIn();
    var n = '<div class="modal-dialog"><div class="modal-content"><div class="modal-header bg-success preloader"><h4 class="modal-title text-center">Loading....<\/h4><\/div><div class="modal-body"><p class="text-center"> <i class="fa  fa-cog fa-spin fa-3x fa-fw"><\/i><span class="sr-only">Loading...<\/span> <\/p><\/div><div class="modal-footer"><button type="button" class="btn btn-default pull-left" data-bs-dismiss="modal">Close<\/button><\/div><\/div><\/div>';
    $('.no-typing').keydown(function (e) {
        e.preventDefault();
        return false;
    });


    $('.modal-link,.lnk-modal').off('click').on("click", function (t) {
        t.preventDefault();
        $("#popup").html(n);
        $("#popup").load($(this).attr("href"), function (response, status, xhr) {
            if (status === "success" && xhr.responseURL && xhr.responseURL !== $(this).attr("href")) {
                window.location.href = xhr.responseURL;
                return;
            }
            $(".checkbox").each(function () {
                if ($(this).prop("checked") === false) {
                    $(this).after('<input type="hidden" name="' + $(this).attr("name") + '" value="false">');
                }
            });
        });
        $("#popup").modal?.("show");
        $("#popup").modal?.({ keyboard: 0 });
    });

    $('.pagination a:not(.get .pagination a)').on('click', function () {
        var page = $.urlParam($(this).attr('href'), 'page');
        $('#pagination-page').val(page);
        $('#Option').val('filter');
        $('.form-paginated').trigger('submit');
        return false;
    });
    $.urlParam = function (url, shows) {
        var results = new RegExp('[\\?&]' + shows + '=([^&#]*)').exec(url);
        if (!results) { return 0; } return results[1] || 0;
    }
    $('.nav.side-menu .parent')
        .hover(function () {
            $(this).find('ul').stop().slideDown();
        }, function () {
            $(this).find('ul').stop().slideUp();
        });


    $('.change-form,.complaint-form').on('submit', function (e) {
        var failed = false;

        if ($('.supporting-document').val() !== undefined && $('.supporting-document').val().toLowerCase().indexOf(".pdf") < 0) {
            $('.form-error').fadeIn();
            failed = true;
        } else {
            $('.form-error').fadeOut();
        }

        if (failed === true) {
            e.preventDefault();
            return false;
        }
    });
    $('.edit-change-form,.edit-complaint-form').on('submit', function (e) {
        var failed = false;
        if ($('.supporting-document').val().length !== 0 && $('.supporting-document').val().toLowerCase().indexOf(".pdf") < 0) {
            $('.form-error').fadeIn();
            failed = true;
        } else {
            $('.form-error').fadeOut();
        }

        if (failed === true) {
            e.preventDefault();
            return false;
        }
    });

    $(document).on("change", ".get-counties",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CountyId").html("");
            $("#CountyId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetCounties/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#CountyId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-towns",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#TownId").html("");
            $("#TownId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetTowns/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#TownId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-communities",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CommunityId").html("");
            $("#CommunityId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetCommunities/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#CommunityId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-villages",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#VillageId").html("");
            $("#VillageId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetVillages/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#VillageId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });



    $(document).on("change", ".get-multipleregions",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#RegionId").html("");
            $(".multiple").multiselect("rebuild");
            if ($(this).val() !== "") {
                $("#StatesId").val("[" + $(this).val() + "]");
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetMultipleRegions/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#RegionId").append($('<option></option>').val(this.id).html(this.name));
                        });
                        $(".multiple").multiselect("rebuild");
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-multiplecommunities",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#CommunityId").html("");
            $(".multiple").multiselect("rebuild");
            if ($(this).val() !== "") {
                $("#DistrictsId").val("[" + $(this).val() + "]");
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetMultipleCommunities/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#CommunityId").append($('<option></option>').val(this.id).html(this.name));
                        });
                        $(".multiple").multiselect("rebuild");
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });


    $(document).on("change", ".get-multipledistricts",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $(".multiple").multiselect("rebuild");
            if ($(this).val() !== "") {
                $("#RegionsId").val("[" + $(this).val() + "]");
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetMultipleDistricts/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                        $(".multiple").multiselect("rebuild");
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });



    $(document).on("change", ".get-districts",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $("#DistrictId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetDistricts/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-reporterdistricts",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#ReporterDistrictId").html("");
            $("#ReporterDistrictId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetDistricts/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#ReporterDistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });


    $(document).on("change", ".get-districts-by-state",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $("#DistrictId").append("<option value=''> Select </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetDistrictsByState/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DistrictId").append($('<option></option>').val(this.id).html(this.name));
                            $("#ReporterDistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-multiple-districts-by-state",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DistrictId").html("");
            $(".multiple").multiselect("rebuild");
            if ($(this).val() !== "") {
                $("#RegionsId").val("[" + $(this).val() + "]");
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetMultipleDistrictsByState/" + "[" + $(this).val() + "]" + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DistrictId").append($('<option></option>').val(this.id).html(this.name));
                        });
                        $(".multiple").multiselect("rebuild");
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-centres",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#RegistrationCentreId,#RegistrationPointId").html("");
            $("#RegistrationCentreId,#RegistrationPointId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetCentres/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#RegistrationCentreId,#RegistrationPointId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-thirdpartysupervisors",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#SupervisorId").html("");
            $("#SupervisorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetThirdPartySupervisors/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#SupervisorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-supervisors",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#SupervisorId").html("");
            $("#SupervisorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetSupervisors/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#SupervisorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-enumerators",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#EnumeratorId").html("");
            $("#EnumeratorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetEnumerators/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#EnumeratorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-partnerenumerators",
        function (e) {
            alert($(this).val());
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#EnumeratorId").html("");
            $("#EnumeratorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetPartnerEnumerators/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#EnumeratorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });


    $(document).on("change", ".get-parnerdevices",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#DataCollectionFirmDeviceId").html("");
            $("#DataCollectionFirmDeviceId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetPartnerDevices/" + $(this).val() + "/" + $('#UserAccessLevel').val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#DataCollectionFirmDeviceId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });
    $(document).on("change", ".get-thirdpartyenumerators",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            $("#EnumeratorId").html("");
            $("#EnumeratorId").append("<option value=''> All </option>");
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetThirdPartyEnumerators/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $(data).map(function () {
                            $("#EnumeratorId").append($('<option></option>').val(this.id).html(this.name));
                        });
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $(document).on("change", ".get-access-level",
        function (e) {
            var working = "<span id ='spin' ><i class='fa fa-spinner fa-spin fa-3x fa-fw'></i></span>";
            if ($(this).val() !== "") {
                $(this).parent().append(working);
                $.ajax({
                    url: "/Data/GetAccessLevel/" + $(this).val(),
                    dataType: "json",
                    crossDomain: true,
                    success: function (json) {
                        var data = json;
                        $('.geo').hide();
                        $('.' + data).show();
                    },
                    error: function (xhr, ajaxOptions, thrownError) {
                    },
                    complete: function () {
                        $("#spin").remove();
                    }
                });
            }
        });

    $('#table,#table-only').DataTable({
        // dom: 'lBfrtip',
        dom: 'rtip',
        "pageLength": 10,
        "order": [],
        "ordering": false,
        "oLanguage": {
            "oPaginate": {
                "sPrevious": "<i class='fa fa-angle-double-left'></i>",
                "sNext": "<i class='fa fa-angle-double-right'></i>"
            }
        }
    });
    $('#table-filter,.table-filter').DataTable({
        // dom: 'lBfrtip',
        dom: 'lfrtip',

        "pageLength": 10,
        "order": [],
        "ordering": false,
        "oLanguage": {
            "oPaginate": {
                "sPrevious": "<i class='fa fa-angle-double-left'></i>",
                "sNext": "<i class='fa fa-angle-double-right'></i>"
            }
        },
    });
    $('#table-sort,.table-sort').DataTable({
        // dom: 'lBfrtip',
        dom: 'lfrtip',
        "pageLength": 10,
        "oLanguage": {
            "oPaginate": {
                "sPrevious": "<i class='fa fa-angle-double-left'></i>",
                "sNext": "<i class='fa fa-angle-double-right'></i>"
            }
        },
    });

    $('.btn-reset').on('click',
        function (e) {
            e.preventDefault();
            $('.filter-list').val('').trigger('change');
            $('.filter-list option').removeAttr('selected');
            $('.select-searchable').val('').trigger('change');
            $('.select-searchable option').removeAttr('selected');

            $(':input').each(function () {
                var type = this.type;
                var tag = this.tagName.toLowerCase(); // normalize case
                // to reset the value attr of text inputs,
                // password inputs, fileUpload and textareas
                if (type === 'text' || type === 'password' || tag === 'textarea' || type === 'file')
                    this.value = "";
                // checkboxes and radios need to have their checked state cleared
                //else if (type == 'radio')
                //    this.checked = false;
                else if (type === 'checkbox')
                    this.checked = false;
                // select elements need to have their 'selectedIndex' property set to -1
                // (this works for both single and multiple select elements)
                else if (tag === 'select') {
                    this.selectedIndex = 0;
                }
            });
            $(':input.multiple').each(function () {
                this.selectedIndex = -1;
                $('.multiselect-selected-text').text('None selected');
            });
            window.location = window.location;// This ensures the page is fully reset

            return false;
        });

    // Handle form submission event
    $('.datatable-form').on('submit', function (e) {
        var form = this;
        // Encode a set of form elements from all pages as an array of names and values
        var table = $('#table-filter').DataTable();
        var params = table.$('input,select,textarea').serializeArray();
        // Iterate over all form elements
        console.log(params);
        alert('');
        $.each(params, function () {
            // If element doesn't exist in DOM
            if (!$.contains(document, form[this.name])) {
                // Create a hidden element
                $(form).append(
                    $('<input>')
                        .attr('type', 'hidden')
                        .attr('name', this.name)
                        .val(this.value)
                );
            }
        });
    });
})(jQuery);