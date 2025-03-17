var isMenuVisible = false;

function toggleMobileMenu() {
    var menu = document.querySelector('.mobile-nav-menu');
    if (isMenuVisible) {
        menu.classList = 'mobile-nav-menu hide-menu';
        isMenuVisible = false;
    } else {
        menu.classList = 'mobile-nav-menu show-menu';
        isMenuVisible = true;
    }
}