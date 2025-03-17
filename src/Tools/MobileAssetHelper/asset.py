import os

from PIL import Image
from shutil import copyfile

# Source asset directory which is shared by customer
src_dir = "C:\\Users\\sanray\\Downloads\\DSIL Mobile Assets"
des_dir = "C:\\Users\\sanray\\Downloads\\DSIL"


def main():
    if not os.path.isdir(src_dir):
        print(f"{src_dir} does not exist")
        return
    if not os.path.isdir(des_dir):
        print(f"{des_dir} does not exist")
        return
    if not len(os.listdir(des_dir)) == 0:
        print(f"{des_dir} is not empty")
        return

    create_icon(src_dir, des_dir, "drawable", "appicon.png", 72)
    create_icon(src_dir, des_dir, "drawable", "appsplashscreen.png", 225)

    create_icon(src_dir, des_dir, "drawable-hdpi", "appicon.png", 72)
    create_icon(src_dir, des_dir, "drawable-hdpi", "appsplashscreen.png", 225)

    create_icon(src_dir, des_dir, "drawable-mdpi", "appicon.png", 48)
    create_icon(src_dir, des_dir, "drawable-mdpi", "appsplashscreen.png", 150)

    create_icon(src_dir, des_dir, "drawable-xhdpi", "appicon.png", 96)
    create_icon(src_dir, des_dir, "drawable-xhdpi", "appsplashscreen.png", 300)

    create_icon(src_dir, des_dir, "drawable-xxhdpi", "appicon.png", 144)
    create_icon(src_dir, des_dir, "drawable-xxhdpi", "appsplashscreen.png", 450)


def create_icon(src_dir, des_dir, drawable, image_name, size):
    path = os.path.join(des_dir, drawable)
    if not os.path.exists(path):
        os.mkdir(path)

    for root, dirs, files in os.walk(src_dir):
        for file in files:
            if file.endswith(".png"):
                image = Image.open(os.path.join(root, file))
                width, height = image.size
                if width == height == size:
                    copyfile(os.path.join(root, file), os.path.join(des_dir, drawable, image_name))
                    return
    print(f"could not find file {image_name} of size {size}")


if __name__ == "__main__":
    main()
