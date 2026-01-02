(function ($) {
    "use strict";

    class NodeToArrayConverter {
        constructor(nodeListVal) {
            this.nodeListVal = nodeListVal;
        }

        get arrayList() {
            return this.converter();
        }

        converter() {
            return Array.prototype.slice.call(this.nodeListVal);
        }
    }

    class AspectRatioOnSVG {
        constructor($, el) {
            this.$ = $;
            this.el = el;
            this.svgParent = ".svg-scaler";
        }

        get ratio() {
            return this.createRatio();
        }

        createRatio() {
            if (this.$(this.el).closest(this.svgParent).length > 0) {
                let svgEl = this.el,
                    svgElViewBox = svgEl.getAttribute("viewBox"),
                    svgElViewBoxArray =
                        svgElViewBox.search(",") === -1
                            ? svgElViewBox.split(" ")
                            : svgElViewBox.split(","),
                    svgWidth = svgElViewBoxArray[2],
                    svgHeight = svgElViewBoxArray[3],
                    svgRatio = (100 * svgHeight) / svgWidth;

                this.$(svgEl)
                    .closest(this.svgParent)
                    .css({
                        paddingBottom: svgRatio + "%",
                    });
            }
        }
    }

    class CustomSelect {
        constructor(customSelectEl) {
            this.customSelectEl = customSelectEl;
        }

        get customSelectSetUp() {
            this.createCustomSelect();
        }

        createCustomSelect() {
            const $customSelectWrap = $(this.customSelectEl).wrap(
                "<div class='js-select-wrap'/>"
            );

            const customSelectSettings = {
                default: {},
                custom: {},
                get combinedSettings() {
                    return $.extend({}, this.default, this.custom);
                },
            };

            $customSelectWrap.append('<div class="original-select d-none"/>');

            $customSelectWrap
                .find(".original-select")
                .append($(this.customSelectEl).clone());

            const $selectizeControl = $(this.customSelectEl).selectize(
                customSelectSettings.combinedSettings
            );

            const selectizeInstance = $selectizeControl[0].selectize;

            if (selectizeInstance.settings.dropdownDirection === "up") {
                let $control = selectizeInstance.$control;
                let offset =
                    selectizeInstance.settings.dropdownParent === "body"
                        ? $control.offset()
                        : $control.position();

                selectizeInstance.$dropdown.css({
                    width: $control.outerWidth(),
                    left: offset.left,
                    bottom: "calc(100% + 4px)",
                });
                selectizeInstance.$dropdown.addClass(
                    "direction-" + selectizeInstance.settings.dropdownDirection
                );
                selectizeInstance.$control.addClass(
                    "direction-" + selectizeInstance.settings.dropdownDirection
                );
                selectizeInstance.$wrapper.addClass(
                    "direction-" + selectizeInstance.settings.dropdownDirection
                );
            }
        }
    }

    class LanguagesDropDownSetUp {
        constructor(languageInputEl) {
            this.languageInputEl = languageInputEl;
        }

        get languageDropDown() {
            return this.createCountryDropDown();
        }

        createCountryDropDown() {
            const globalCountryData = window.intlTelInputGlobals.getCountryData();
            const $languageInputWrap = $(this.languageInputEl).closest(
                ".js-languages-wrap"
            );

            if ($languageInputWrap.length) {
                const languageData = globalCountryData.map((obj, i) => ({
                    ...obj,
                    id: i + 1,
                }));

                const languageInputSettings = {
                    default: {
                        valueField: "id",
                        searchField: "name",
                        options: languageData,
                        render: {
                            option: function (data, escape) {
                                const isoName = data.iso2;
                                return (
                                    '<div class="country-data-option">' +
                                    '<div class="iti__flag-box"><div class="iti__flag iti__' +
                                    escape(isoName) +
                                    '"></div></div>' +
                                    '<span class="country-name">' +
                                    escape(isoName) +
                                    "</span>" +
                                    "</div>"
                                );
                            },
                            item: function (data, escape) {
                                const isoName = data.iso2;
                                const countryName = data.name;
                                return (
                                    '<div class="country-data-item" title="' +
                                    escape(countryName) +
                                    '">' +
                                    '<div class="iti__flag-box"><div class="iti__flag iti__' +
                                    escape(isoName) +
                                    '"></div></div>' +
                                    '<span class="country-name">' +
                                    escape(isoName) +
                                    "</span>" +
                                    "</div>"
                                );
                            },
                        },
                    },
                    custom: {},
                    get combinedSettings() {
                        return $.extend({}, this.default, this.custom);
                    },
                };

                const $selectizeControl = $(this.languageInputEl).selectize(
                    languageInputSettings.combinedSettings
                );

                const selectizeInstance = $selectizeControl[0].selectize;

                selectizeInstance.setValue([1]);

                if (selectizeInstance.settings.dropdownDirection === "up") {
                    let $control = selectizeInstance.$control;
                    let offset =
                        selectizeInstance.settings.dropdownParent === "body"
                            ? $control.offset()
                            : $control.position();

                    selectizeInstance.$dropdown.css({
                        width: $control.outerWidth(),
                        left: offset.left,
                        bottom: "calc(100% + 4px)",
                    });
                    selectizeInstance.$dropdown.addClass(
                        "direction-" + selectizeInstance.settings.dropdownDirection
                    );
                    selectizeInstance.$control.addClass(
                        "direction-" + selectizeInstance.settings.dropdownDirection
                    );
                    selectizeInstance.$wrapper.addClass(
                        "direction-" + selectizeInstance.settings.dropdownDirection
                    );
                }
            }
        }
    }

    class DatePicker {
        constructor(datePickerInputEl) {
            this.datePickerInputEl = datePickerInputEl;
        }

        get datePickerSetup() {
            this.createDatePicker();
        }

        createDatePicker() {
            const $datePickerInputElWrap = $(this.datePickerInputEl).closest(
                ".js-datepicker-wrap"
            );

            if ($datePickerInputElWrap.length) {
                // Date Picker Custom Options Attr
                const customOptionsDataAttr = $datePickerInputElWrap.attr(
                    "data-datepicker-customization-id"
                );

                // Date Picker Custom Options
                const customOptionsData = !customOptionsDataAttr
                    ? {}
                    : {
                        mode: "range",
                    };

                const datePickerSettings = {
                    default: {
                        enableTime: false,
                        dateFormat: "M d, Y",
                        onDayCreate: function (dObj, dStr, fp, dayElem) {
                            $(dayElem).wrapInner('<span class="flatpickr-day-text"/>');
                        },
                        onChange: function (selectedDates, dateStr, instance) {
                            const element = instance.element;

                            const datePickerPlaceholder = $(element)
                                .closest(".js-datepicker-wrap")
                                .find(".datepicker-placeholder");

                            // Fix bug where error classes are not removed when time has been selected
                            if (
                                $(element).closest(".js-form-validate").length &&
                                element.hasAttribute("required")
                            ) {
                                element.classList.remove("error");
                                element.classList.add("valid");
                                element.nextSibling.style.display = "none";
                            }

                            // With Custom PLaceholder Functionality
                            if (datePickerPlaceholder.length) {
                                datePickerPlaceholder
                                    .find(".datepicker-placeholder-text")
                                    .text(dateStr);
                            }
                        },
                    },
                    custom: customOptionsData,
                    get combinedSettings() {
                        return $.extend({}, this.default, this.custom);
                    },
                };

                flatpickr(this.datePickerInputEl, datePickerSettings.combinedSettings);
            }
        }
    }

    class DragDrop {
        constructor(dragDropEl) {
            this.dragDropEl = dragDropEl;
        }

        get dragDropSetup() {
            this.createDragDrop();
        }

        createDragDrop() {
            const dropZonePreviewTemplate = `<div class="dz-preview dz-file-preview d-block mt-6">

  <div class="d-flex align-items-center">
    <div class="dz-image flex-shrink-0"><img data-dz-thumbnail /></div>

    <div class="dz-details flex-grow-1 ms-3 me-7">
      <div class="dz-filename fs-6 mb-1"><span data-dz-name></span></div>
      <div class="dz-size fs-7 text-gray-600"><span data-dz-size></span></div>
    </div>
  </div>

  <div class="dz-progress progress my-4">
    <span class="dz-upload progress-bar bg-success" data-dz-uploadprogress></span>
  </div>

  <div class="dz-error-message bg-danger"><span data-dz-errormessage></span></div>

  <div class="dz-success-mark text-success">
    <i class="bi bi-check-circle"></i>
  </div>

  <div class="dz-error-mark text-danger">
    <i class="bi bi-dash-circle"></i>
  </div>
</div>`;

            const dropZoneSettings = {
                default: {
                    url: "/",
                    addRemoveLinks: true,
                    previewTemplate: dropZonePreviewTemplate,
                    dictRemoveFile:
                        "<span class='fs-5 text-gray-600'><i class='bi bi-trash3 cursor-pointer'></i></span>",
                },
                custom: {},
                get combinedSettings() {
                    return $.extend({}, this.default, this.custom);
                },
            };

            const dropZone = new Dropzone(
                this.dragDropEl,
                dropZoneSettings.combinedSettings
            );

            // File size conversion
            Dropzone.prototype.filesize = function (bytes) {
                let selectedSize = 0;
                let selectedUnit = "b";
                let units = ["kb", "mb", "gb", "tb"];

                if (Math.abs(bytes) < parseInt(this.options.filesizeBase)) {
                    selectedSize = bytes;
                } else {
                    var u = -1;
                    do {
                        bytes /= parseInt(this.options.filesizeBase);
                        ++u;
                    } while (
                        Math.abs(bytes) >= parseInt(this.options.filesizeBase) &&
                        u < units.length - 1
                    );

                    selectedSize = bytes.toFixed(1);
                    selectedUnit = units[u];
                }

                return `<strong>${selectedSize}</strong> ${this.options.dictFileSizeUnits[selectedUnit]}`;
            };
        }
    }

    let $document = $(document);

    let app = {
        init: function () {
            $document.ready(
                this.bgImgs(),
                this.svgAspectRatios(),
                this.customSelectField(),
                this.dropzone(),
                this.languagesDropDownField(),
                this.datePickerField(),
                this.passwordToggleView(),
                this.autoFocusTextField(),
                this.carousel(),
                this.formValidation(),
                this.customDropDown(),
                this.customScrollbar(),
                this.sideMenu()
            );
        },
        bgImgs: function () {
            const bgImgsEls = document.querySelectorAll(".bg-img");

            if (bgImgsEls.length) {
                const bgImgsArray = new NodeToArrayConverter(bgImgsEls).arrayList;

                bgImgsArray.forEach((bgImg) => {
                    let $img = $(bgImg).find("img"),
                        imgUrl = $img.attr("src");

                    $(bgImg).css({
                        backgroundImage: `url("${imgUrl}")`,
                    });

                    $img.hide();
                });
            }
        },
        svgAspectRatios: function () {
            const svgEls = document.querySelectorAll("svg");

            if (svgEls.length) {
                const svgElsArray = new NodeToArrayConverter(svgEls).arrayList;

                svgElsArray.forEach((svgEl) => {
                    new AspectRatioOnSVG($, svgEl).ratio;
                });
            }
        },
        customSelectField: function () {
            const customSelects = document.querySelectorAll(".js-select");

            if (customSelects.length) {
                const customSelectsArray = new NodeToArrayConverter(customSelects)
                    .arrayList;

                customSelectsArray.forEach((customSelect) => {
                    new CustomSelect(customSelect).customSelectSetUp;
                });
            }
        },
        dropzone: function () {
            const dropZoneEls = document.querySelectorAll(".js-dropzone");

            if (dropZoneEls.length) {
                const dropZoneElsArray = new NodeToArrayConverter(dropZoneEls)
                    .arrayList;

                dropZoneElsArray.forEach((dropZoneEl) => {
                    // Dropzone Instance
                    new DragDrop(dropZoneEl).dragDropSetup;
                });
            }
        },
        languagesDropDownField: function () {
            const languageInputs = document.querySelectorAll(".js-languages");

            if (languageInputs.length) {
                const languageInputsArray = new NodeToArrayConverter(languageInputs)
                    .arrayList;

                languageInputsArray.forEach((languageInputEl) => {
                    new LanguagesDropDownSetUp(languageInputEl).languageDropDown;
                });
            }
        },
        datePickerField: function () {
            const datePickerEls = document.querySelectorAll(".js-datepicker");

            if (datePickerEls.length) {
                const datePickerElsArray = new NodeToArrayConverter(datePickerEls)
                    .arrayList;

                datePickerElsArray.forEach((datePickerInput) => {
                    new DatePicker(datePickerInput).datePickerSetup;
                });
            }
        },
        passwordToggleView: function () {
            const togglePwdViewEls = document.querySelectorAll(".js-toggle-pwd");

            if (togglePwdViewEls.length) {
                const togglePwdViewElsArray = new NodeToArrayConverter(togglePwdViewEls)
                    .arrayList;

                togglePwdViewElsArray.forEach((togglePwdViewEl) => {
                    const $togglePwdViewEl = $(togglePwdViewEl);

                    const $togglePwdViewElParent = $togglePwdViewEl.closest(
                        ".js-toggle-pwd-wrap"
                    );

                    if ($togglePwdViewElParent) {
                        const togglePwdSettings = {
                            default: {
                                passwordHideClass: "bi bi-eye-slash",
                                passwordViewClass: "bi bi-eye",
                            },
                            custom: {},
                            get combinedSettings() {
                                return $.extend({}, this.default, this.custom);
                            },
                        };

                        const $togglePwdViewIcon =
                            $togglePwdViewElParent.find(".toggle-pwd-icon");

                        $togglePwdViewIcon.addClass(
                            `disabled ${togglePwdSettings.combinedSettings.passwordHideClass}`
                        );

                        $togglePwdViewEl.on("keyup", function () {
                            if ($(this).val()) {
                                $togglePwdViewIcon.removeClass("disabled");
                            } else {
                                $togglePwdViewIcon.addClass("disabled");
                            }
                        });

                        $togglePwdViewIcon.on("click", function () {
                            if ($togglePwdViewEl.val()) {
                                if ($togglePwdViewEl.attr("type") == "text") {
                                    $togglePwdViewEl.attr("type", "password");
                                    $(this).addClass(
                                        togglePwdSettings.combinedSettings.passwordHideClass
                                    );
                                    $(this).removeClass(
                                        togglePwdSettings.combinedSettings.passwordViewClass
                                    );
                                } else if ($togglePwdViewEl.attr("type") == "password") {
                                    $togglePwdViewEl.attr("type", "text");
                                    $(this).removeClass(
                                        togglePwdSettings.combinedSettings.passwordHideClass
                                    );
                                    $(this).addClass(
                                        togglePwdSettings.combinedSettings.passwordViewClass
                                    );
                                }
                            }
                        });
                    }
                });
            }
        },
        autoFocusTextField: function () {
            const autoFocusWrapEls = document.querySelectorAll(".js-auto-focus-wrap");

            if (autoFocusWrapEls.length) {
                const autoFocusWrapElsArray = new NodeToArrayConverter(autoFocusWrapEls)
                    .arrayList;

                autoFocusWrapElsArray.forEach((autoFocusWrapEl) => {
                    const $autoFocusEl = $(autoFocusWrapEl).find(".js-auto-focus");

                    $autoFocusEl.keyup(function () {
                        // Deleting Value
                        if (this.value.length == 0) {
                            $(this).blur().parent().prev().children(".js-auto-focus").focus();
                            $(this).blur().prev(".js-auto-focus").focus();
                        }

                        // Adding Value
                        if (this.value.length == this.maxLength) {
                            $(this).blur().parent().next().children(".js-auto-focus").focus();
                            $(this).blur().next(".js-auto-focus").focus();
                        }
                    });
                });
            }
        },
        carousel: function () {
            const carouselEls = document.querySelectorAll(".js-carousel");

            if (carouselEls.length) {
                const carouselElsArray = new NodeToArrayConverter(carouselEls)
                    .arrayList;

                carouselElsArray.forEach((carouselEl) => {
                    const $carouselElWrap = $(carouselEl).closest(".js-carousel-wrapper");

                    if ($carouselElWrap.length) {
                        // Carousel Custom Options Attr
                        const customOptionsDataAttr = $carouselElWrap.attr(
                            "data-carousel-customization-id"
                        );

                        // Carousel Custom Options
                        const customOptionsData = !customOptionsDataAttr
                            ? {}
                            : carouselCustomizations.hasOwnProperty(customOptionsDataAttr)
                                ? carouselCustomizations[customOptionsDataAttr].customOptions(
                                    carouselEl
                                )
                                : {};

                        const carouselPagination =
                            $carouselElWrap.find(".swiper-pagination")[0];

                        const carouselPrevNav = $carouselElWrap.find(
                            ".swiper-button-prev"
                        )[0];

                        const carouselNextNav = $carouselElWrap.find(
                            ".swiper-button-next"
                        )[0];

                        const carouselMultiplePrevNavs = carouselEl.querySelectorAll(
                            ".carousel-nav-multiple-prev"
                        );

                        const carouselMultipleNextNavs = carouselEl.querySelectorAll(
                            ".carousel-nav-multiple-next"
                        );

                        const carouselSettings = {
                            default: {
                                navigation: {
                                    nextEl: carouselNextNav,
                                    prevEl: carouselPrevNav,
                                },
                                pagination: {
                                    el: carouselPagination,
                                    type: "bullets",
                                    clickable: true,
                                },
                                autoplay: {
                                    delay: 5000,
                                },
                                loop: true,
                            },
                            custom: customOptionsData,
                            get combinedSettings() {
                                return $.extend({}, this.default, this.custom);
                            },
                        };

                        const swiperCarousel = new Swiper(
                            carouselEl,
                            carouselSettings.combinedSettings
                        );

                        carouselMultiplePrevNavs.forEach((el) => {
                            el.addEventListener("click", () => swiperCarousel.slidePrev());
                        });

                        carouselMultipleNextNavs.forEach((el) => {
                            el.addEventListener("click", () => swiperCarousel.slideNext());
                        });
                    }
                });
            }
        },
        formValidation: function () {
            const formValidations = document.querySelectorAll(".js-form-validate");

            if (formValidations.length) {
                const formValidationsArray = new NodeToArrayConverter(formValidations)
                    .arrayList;

                formValidationsArray.forEach((formValidation) => {
                    const $validateFormEl = $(formValidation);

                    const $requiredElements = $validateFormEl.find("[required]");

                    const $submitButton = $validateFormEl.find(".js-submit-btn");

                    const validationSettings = {
                        default: {
                            errorPlacement: function (error, element) {
                                $(element).each(function () {
                                    const $input = $(this);

                                    // Display Error
                                    $input.after(error);

                                    // Add Error Class To Form Control Wrap
                                    $input.after(
                                        '<span class="error-icon"><i class="bi bi-exclamation-circle"></i></span>'
                                    );

                                    // Form Check Input Placement
                                    if ($input.closest(".form-check").length) {
                                        $input.closest(".form-check").append(error);
                                    }
                                });
                            },
                        },
                        custom: {},
                        get combinedSettings() {
                            return $.extend({}, this.default, this.custom);
                        },
                    };

                    const validateFormInstance = $validateFormEl.validate(
                        validationSettings.combinedSettings
                    );

                    // Disable Submit Form By Default if required items are present
                    if ($requiredElements.length) {
                        $submitButton.prop("disabled", true);
                    }

                    // Password Method
                    $.validator.addMethod(
                        "passwordCheck",
                        function (value, element) {
                            const lengthReqCheck = $validateFormEl.find(
                                ".js-password-checklist-length"
                            );

                            const charReqCheck = $validateFormEl.find(
                                ".js-password-checklist-characters"
                            );

                            const passClass = "password-checklist-item-pass";

                            let lengthValid = true;
                            let charValid = true;

                            // Check password length
                            if (value.length >= 8) {
                                lengthReqCheck.addClass(passClass);
                            } else {
                                lengthReqCheck.removeClass(passClass);
                                lengthValid = false;
                            }

                            // Check for special character, uppercase letter and number
                            if (
                                // Special Character Check
                                /[!@#$%^&*(),.?":{}|<>]/.test(value) &&
                                // Uppercase Letter Check
                                /[A-Z]/.test(value) &&
                                // Number Check
                                /\d/.test(value)
                            ) {
                                charReqCheck.addClass(passClass);
                            } else {
                                charReqCheck.removeClass(passClass);
                                charValid = false;
                            }

                            return this.optional(element) || (lengthValid && charValid);
                        },
                        "Password must be at least 8 characters long and contain at least one number, one uppercase letter, and one special character."
                    );

                    const $passwordInputs = $validateFormEl.find(
                        "input[type='password'][required]"
                    );

                    if ($passwordInputs.length) {
                        const $passwordMainEl = $passwordInputs.filter(".js-main-password");

                        const $confirmPasswordEl = $passwordInputs.filter(
                            ".js-confirm-password"
                        );

                        $passwordMainEl.rules("add", {
                            passwordCheck: true,
                        });
                        $confirmPasswordEl.rules("add", {
                            equalTo: $passwordMainEl,
                        });
                    }

                    $requiredElements.each(function () {
                        const $thisEl = $(this);

                        $thisEl.on("keyup change", function () {
                            if ($validateFormEl.valid()) {
                                $submitButton.prop("disabled", false);
                            } else {
                                $submitButton.prop("disabled", true);
                            }
                        });
                    });
                });
            }
        },
        customDropDown: function () {
            const customDropDowns = document.querySelectorAll(".js-custom-dropdown");

            if (customDropDowns.length) {
                const customDropDownsArr = new NodeToArrayConverter(customDropDowns)
                    .arrayList;

                customDropDownsArr.forEach((customDropdown) => {
                    const bootstrapDropDownInstance = new bootstrap.Dropdown(
                        customDropdown,
                        {
                            autoClose: "outside",
                        }
                    );

                    const closeDropDown = $(customDropdown)
                        .next(".dropdown-menu")
                        .find(".js-close-dropdown")[0];

                    closeDropDown.addEventListener("click", () =>
                        bootstrapDropDownInstance.hide()
                    );
                });
            }
        },
        customScrollbar: function () {
            const customScrollBarEls = document.querySelectorAll(".js-scrollbar");

            if (customScrollBarEls.length) {
                const customScrollBarElsArray = new NodeToArrayConverter(
                    customScrollBarEls
                ).arrayList;

                customScrollBarElsArray.forEach((customScrollBarEl) => {
                    const scrollbarInstance = Scrollbar.init(customScrollBarEl, {
                        damping: 0.06,
                        alwaysShowTracks: true,
                    });
                });
            }
        },
        sideMenu: function () {
            const body = document.body;
            const sideMenu = document.querySelector(".page-sidebar");
            const closeSideMenuTrigger = document.querySelector(
                ".page-sidebar-close"
            );
            const openCloseSideMenuTrigger = document.querySelector(
                ".page-sidebar-open-close"
            );

            const openCloseSideMenu = () => {
                if (body.classList.contains("sidebar-closed")) {
                    body.classList.remove("sidebar-closed-can-extend");
                }

                body.classList.toggle("sidebar-closed");
            };

            const showMenuOnMouseOver = () => {
                if (body.classList.contains("sidebar-closed")) {
                    body.classList.add("sidebar-closed-can-extend");
                }
            };
            const showMenuOnMouseLeave = () => {
                if (
                    body.classList.contains("sidebar-closed", "sidebar-closed-can-extend")
                ) {
                    body.classList.remove("sidebar-closed-can-extend");
                }
            };

            if (openCloseSideMenuTrigger) openCloseSideMenuTrigger.addEventListener("click", openCloseSideMenu);

            sideMenu.addEventListener("transitionend", showMenuOnMouseOver);
            sideMenu.addEventListener("mouseleave", showMenuOnMouseLeave);

            /* 	sideMenu.addEventListener("mouseover", showMenuOnMouseOver);

            sideMenu.addEventListener("mouseout", showMenuOnMouseOut); */

            /* closeSideMenuTrigger.addEventListener("click", closeSideMenu); */

            /* const body = document.body;
            const openSideMenu = document.querySelector(".side-menu-open");
            const closeSideMenuEl = document.querySelector(".side-menu-close");
            const toggleMenu = {
                open: () => {
                    $(body).addClass("side-menu-opened");
                },
                close: () => {
                    $(body).removeClass("side-menu-opened");
                },
            };

            // Trigger Menu Open
            $(openSideMenu).on("click", function () {
                toggleMenu.open();
            });

            // Trigger Menu Close
            $(closeSideMenuEl).on("click", function () {
                toggleMenu.close();
            });

            $(document).click(function (e) {
                if (e.target == document.querySelector(".page-wrapper")) {
                    toggleMenu.close();
                }
            }); */
        },
    };

    app.init();
})(jQuery);
