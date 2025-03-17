document.addEventListener('keypress', (e) => {
    const allBackgroundElements = document.querySelectorAll('a, .course-card-container, [tabindex="0"]');
    const courseCardElements = document.querySelectorAll('.course-card-container');
    const cancelButton = document.querySelector('[name="Cancel"]');
    if (courseCardElements !== null) {
        for (const cardElement of courseCardElements) {
            if (cardElement.getAttribute("id") === e.target.getAttribute("id")) {
                var dialogElement = document.getElementById('modalContent');
                dialogElement.focus();
                if (e.keyCode === 13) {
                    for (let element of allBackgroundElements) {
                        element.setAttribute('tabindex', "-1");
                    }
                }
            }
        }
    }
    if (cancelButton !== null) {
        if (e.target.getAttribute("name") === cancelButton.getAttribute("name")) {
            if (e.keyCode === 13) {
                for (let element of allBackgroundElements) {
                    element.setAttribute('tabindex', "0");
                }
                var cancelId = e.target.getAttribute("id");
                var idDescription = cancelId.split("-");
                document.getElementById(idDescription[2]).focus();
            }
        }
    }
}, true);