const CompressionPlugin = require('compression-webpack-plugin');
const HtmlWebpackPlugin = require('html-webpack-plugin');
const MiniCssExtractPlugin = require('mini-css-extract-plugin');
const CssMinimizerPlugin = require('css-minimizer-webpack-plugin');
const TerserPlugin = require('terser-webpack-plugin');
const HtmlWebpackChangeAssetsExtensionPlugin = require('./html-webpack-change-assets-extension-plugin-wp5');
module.exports = {
    context: __dirname,
    entry: './app.jsx',
    output: {
        path: __dirname + '/dist',
        publicPath: "/Scripts/react/dist/",
        filename: '[name].[contenthash].bundle.js'
    },
    resolve: {
        extensions: ['.ts', ".jsx", '.tsx', '.js', '.json'],
        modules: [
            './components/editor',
            './node_modules'
        ]
    },
    module: {
        rules: [
            {
                test: /\.(js|jsx)$/,
                exclude: /node_modules/,
                use: {
                    loader: 'babel-loader',
                }
            },
            {
                test: /\.tsx?$/,
                loader: "ts-loader"
            },
            {
                test: /\.css$/i,
                use: [
                    { loader: MiniCssExtractPlugin.loader },
                    { loader: 'css-loader', options: { modules: false }}
                ],
            },
            {
                test: /\.(png|jp(e*)g|svg)$/,
                use: ['file-loader']
            }
        ]
    },
    plugins: [
        new HtmlWebpackPlugin({
            jsExtension: '.gz',
            template: './index.html',
            filename: './index.html' //relative to root of the application
        }),
        new CompressionPlugin({
            test: /\.js(\?.*)?$/i,
            deleteOriginalAssets: true
        }),
        new HtmlWebpackChangeAssetsExtensionPlugin(),
        new MiniCssExtractPlugin({filename: "[name].[contenthash].css"})
    ],
    optimization: {
        runtimeChunk: 'single',
        minimizer: [
            new CssMinimizerPlugin({ include: /\.css$/i }),
            new TerserPlugin(),
        ],
        splitChunks: {
            chunks: 'all',
            minSize: 2450000,
            maxSize: 5000000,
            cacheGroups: {
                vendor: {
                    reuseExistingChunk: true,
                    test: /[\\/]node_modules[\\/]/,
                    // test: /[\\/]node_modules[\\/](react|react-dom|redux|office-ui-fabric-react)[\\/]/,
                    name: 'vendor',
                    chunks: 'all'
                }
            }
        },
    }
}