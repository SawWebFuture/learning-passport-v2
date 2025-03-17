function onCardClick(courseId) {
    var xhr = new XMLHttpRequest();

    xhr.onload = function () {
        if (xhr.status >= 200 && xhr.status < 300) {
            var bodyElement = document.getElementById("main-wrapper");
            var modalRoot = document.getElementById('modalRoot');
            var modalContentContainer = document.getElementById('modalContent');
            var response = JSON.parse(xhr.response);
            modalContentContainer.innerHTML = '<div class="course-card-container__course-image-div hide"><picture class="course-card-container__picture-container">' + _RenderCourseImage(response.CourseImage, response.CourseName) + '</picture></div><div class="modal-container___content-scroll" tabindex="0"><p class="modal-container___heading" aria-label="' + response.CourseName + '">' + response.CourseName + '</p><p class="modal-container__subheading" aria-label="' + glb_lessons_text + '">' + glb_lessons_text + '</p><ul class="modal-container__list">' + _RenderList(response.CourseItems) + '</ul></div><div class="modal-container__footer-actions"><button onkeypress="CloseModal()" onclick="CloseModal()" class="themed-button-secondary" data-automation-id="course-cancle-button" id="cancel-button-' + courseId + '" name="Cancel">' + glb_cancel + '</button><button onkeypress="SignIn()" onclick="SignIn()" class="themed-button-primary" data-automation-id="course-register-button" id="submit-button" name="Submit">' + glb_register + '</button></div>';
            modalRoot.style.display = 'block';
            bodyElement.style.overflow = 'hidden';
            bodyElement.style.position = 'relative';
            bodyElement.style.height = '100%';
        }
    }

    xhr.open('GET', '/api/v1/Courses/' + courseId + '/Metadata');
    xhr.send();
}

function CloseModal() {
    var bodyElement = document.getElementById("main-wrapper");
    var modalRoot = document.getElementById('modalRoot');
    modalRoot.style.display = 'none';
    bodyElement.style.overflow = 'visible';
    bodyElement.style.position = 'relative';
    bodyElement.style.height = 'auto';
}

function SignIn(isMobile) {
    if (PhoneAuthMigrationEnabledDate) {
        if(!JSON.parse(window.localStorage.getItem('noPhoneAuthModalAgain'))) {
            var eleClassName = (isMobile) ? 'auth-migration__mobile-modal' : 'auth-migration__web-modal'
            var modalEle = document.getElementsByClassName(eleClassName)[0];
            modalEle.style.display = 'block';
        } else {
            window.location.assign(signInURL);
        }
    } else {
        window.location.assign(signInURL);
    }
}

function _RenderList(items) {
    return items && items.reduce(function (curr, item, index) {
        curr = curr + `<li class="lesson-item${index}" aria-labelledby="lesson-list-content${index}"><p id="lesson-list-content${index}">` + item + '</p></li>';
        return curr;
    }, "");
}

function _RenderCourseImage(courseImage, name) {
    if (courseImage && courseImage !== null) {
        var sizes = _ParseCourseImageURL(courseImage);
        return '<source class="webpSource" data-srcset=' + sizes.webp + ' type="image/webp" /><img id="imageSource" class="course-card-container__course-image" src=' + sizes.default + ' alt="' + name + '" />';
    } else {
        return '<img class="course-card-container__course-image imageSource" src="Content/images/media_fallback_icon_350px.jpeg" alt="' + name + '" />';
    }
}

function _ParseCourseImageURL(url) {
    var sizes = Object.keys(defaultCourseImagesize);
    return sizes.reduce(function(acc, curr) {
        var extentionIndex = url.lastIndexOf('.');
        let tokenStartIndex = url.indexOf('?');
        var fileName = url.slice(0, extentionIndex);
        var extension = url.slice(extentionIndex + 1, url.length);
        if (curr === 'default') {
            acc[curr] = url;
        } else {
            fileName = fileName + '_' + curr;
            if (curr === 'webp') {
                extension = 'webp';
            }

            acc[curr] = fileName + '.' + extension;
            acc[curr] = decodeURI(acc[curr]);
            acc[curr] = encodeURI(acc[curr]);

            if (tokenStartIndex !== -1) {
                acc[curr] += url.substring(tokenStartIndex);
            }
        }
        return acc;
    }, {});
}

function _HandleLanguageClick(event) {
    var element = event.target;
    var lang = element.getAttribute('data-lang');
    var key = langDict[lang];
    event.preventDefault();
    if (key) {
        document.cookie = "_culture=" + key + ";max-age=31536000";
        window.location.reload();
    }
}

function _HandleLanguageSelect(lang) {
    const key = langDict[lang];
    if (key) {
        document.cookie = "_culture=" + key + ";max-age=31536000";
        window.location.reload();
    }
}

function LogOut() {
    if (idpType === "Phone") {
        var iframeSO = document.createElement('iframe');
        iframeSO.src = phoneAuthSignout;
        iframeSO.hidden = true;
        iframeSO.onload = function() {
            document.body.removeChild(iframeSO);
        };
        document.body.appendChild(iframeSO);
    }
}

function HandleImageError(event, id) {
    var parent = event.target.parentElement;
    if (parent) {
        var webPimg = parent.querySelector('.webpSource');
        webPimg && parent.removeChild(webPimg);
    }
}

function OnLanguageModalOpen(event,type=false){
    event.stopPropagation();
    if(type){
        const radioButtons = document.querySelectorAll('input[name="landing-page-languages-options-list"]');
        let selectedLanguage;
        for (const radioButton of radioButtons) {
            if (radioButton.checked) {
                selectedLanguage = radioButton.value;
                break;
            }
        }
        _HandleLanguageSelect(selectedLanguage)
    }
    const modal = document.querySelector(".landing-language_menu-modal");
    modal.classList.toggle("show-landing-language__modal");  
}

function OnBannerScrollListener() {
    var bannerWrapper = document.querySelector('.main-content-wrapper__banner-container');
    var navbarWrapper = document.querySelector('.header-wrapper__main-nav-wrapper');
    var signInButton = document.querySelector('.header__signing-button');

    // Scrolled beyond banner
    if (window.scrollY > bannerWrapper.clientHeight) {
        navbarWrapper.classList = "header-wrapper__main-nav-wrapper color-navbar";
        signInButton.classList = 'header__signing-button sign-in-button-invert';
    } else {
        navbarWrapper.classList = "header-wrapper__main-nav-wrapper";
        signInButton.classList = 'header__signing-button';
    }
}

function _HideModal(id) {
    var element = document.querySelector('#' + id);
    if (element) {
        element.style.display = "none";
    }
}

function _handleMigrationCheckbox(event) {
    if(event.target.checked) {
        document.getElementById('no-info-again').setAttribute('checked',true);
    } else {
        document.getElementById('no-info-again').removeAttribute('checked');
    }
}

function _handleAuthMigrationModal(isOkClicked, isMobile) {
  var dontShowCheckbox = document.getElementById('no-info-again').checked;
  var eleClassName = (isMobile) ? 'auth-migration__mobile-modal' : 'auth-migration__web-modal'
  var modalEle = document.getElementsByClassName(eleClassName)[0];
  if(dontShowCheckbox) {
    window.localStorage.setItem("noPhoneAuthModalAgain", JSON.stringify(true))
  }

  if (isOkClicked){
    window.location.assign(signInURL);
  } else {
    modalEle.style.display = 'none';
  }
}