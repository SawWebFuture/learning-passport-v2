export const initializeVH = () => {
    const vhHelper = window.innerHeight * 0.01;
    document.documentElement !== null && document.documentElement.style.setProperty('--vh', vhHelper+'px');
    window.addEventListener('resize', () => {
        const vhHelperResize = window.innerHeight * 0.01;
        document.documentElement !== null && document.documentElement.style.setProperty('--vh', vhHelperResize+'px');
    });
};