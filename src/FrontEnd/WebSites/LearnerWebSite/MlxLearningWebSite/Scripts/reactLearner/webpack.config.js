const path = require('path');
const createStyledComponentsTransformer = require('typescript-plugin-styled-components').default;
const ForkTsCheckerWebpackPlugin = require('fork-ts-checker-webpack-plugin');
const styledComponentsTransformer = createStyledComponentsTransformer();
const MomentLocalesPlugin = require('moment-locales-webpack-plugin');
const HtmlWebpackPlugin = require('html-webpack-plugin');
const CompressionPlugin = require('compression-webpack-plugin');
const HtmlWebpackChangeAssetsExtensionPlugin = require('./html-webpack-change-assets-extension-plugin-wp5');
const WorkboxWebpackPlugin = require('workbox-webpack-plugin');
const LodashModuleReplacementPlugin = require('lodash-webpack-plugin');
const MiniCssExtractPlugin = require('mini-css-extract-plugin');
const ImageMinimizerPlugin = require("image-minimizer-webpack-plugin");

const additionalPrecacheFiles = require('./additionalPrecacheFiles.ts');

// Check Node.js version - @squoosh/lib has issues with Node v24+
const nodeVersion = process.version.match(/^v(\d+)/)?.[1];
const isNode24Plus = nodeVersion && parseInt(nodeVersion, 10) >= 24;

module.exports = {
  entry: {
    app: path.resolve(__dirname, "src/index.tsx"),
  },
  output: {
    path: path.resolve(__dirname, 'dist'),
    chunkFilename: '[name].[contenthash].chunk.js',
    publicPath: "/Scripts/reactLearner/dist/",
    filename: '[name].[contenthash].bundle.js'
  },

  resolve: {
    // Add '.ts' and '.tsx' as resolvable extensions.
    extensions: [".ts", ".tsx", ".js", ".json"],
    alias: {
      'react-pdf': 'react-pdf/dist/esm'
    }
  },

  module: {
    strictExportPresence: true,
    rules: [
      {
        test: /\.js$/,
        loader: require.resolve('babel-loader'),
        exclude: /node_modules/,
        options: {
          compact: true
        }
      },
      // All files with a '.ts' or '.tsx' extension will be handled by 'awesome-typescript-loader'.
      {
        test: /\.tsx?$/,
        include: path.join(__dirname, "src"),
        exclude: /node_modules/,
        use: [
          { loader: "babel-loader" },
          {
            loader: "ts-loader",
            options: {
              transpileOnly: true
            }
          }
        ]
      },

      // All output '.js' files will have any sourcemaps re-processed by 'source-map-loader'.
      { enforce: "pre", test: /\.js$/, loader: "source-map-loader" },

      // Style Loader for css
      {
        test: /\.css$/,
        use: [
          { loader: MiniCssExtractPlugin.loader },
          { loader: 'css-loader', options: { modules: false } }
        ],
      },

      {
        test: /\.(woff(2)?|ttf|eot)(\?v=\d+\.\d+\.\d+)?$/,
        type: 'asset/resource'
      },

      // Image Loader
      {
        test: /\.(gif|png|jpe?g|svg)$/i,
        type: 'asset'
      }
    ]
  },
  stats: {
    // suppress "export not found" warnings about re-exported types
    warningsFilter: /export .* was not found in/
  },
  plugins: [
    new WorkboxWebpackPlugin.InjectManifest({
      swSrc: './src/serviceWorker/service-worker.ts',
      swDest: '../../../service-worker.js',
      exclude: [/\.LICENSE\.txt$/i, /cmaps/],
      additionalManifestEntries: additionalPrecacheFiles,
      maximumFileSizeToCacheInBytes: 5000000
    }),
    new HtmlWebpackPlugin({
      jsExtension: '.gz',
      template: './src/index.html',
      filename: './index.html' //relative to root of the application
    }),
    new ForkTsCheckerWebpackPlugin({ typescript: true }),
    new LodashModuleReplacementPlugin(),
    new MomentLocalesPlugin({
      localesToKeep: ['en'],
    }),
    new CompressionPlugin({
      test: /\.js(\?.*)?$/i,
      deleteOriginalAssets: true
    }),
    new HtmlWebpackChangeAssetsExtensionPlugin(),
    new MiniCssExtractPlugin({ filename: "[name].[contenthash].css" })
  ],
  optimization: {
    runtimeChunk: 'single',
    splitChunks: {
      cacheGroups: {
        vendor1: {
          test: /[\\/]node_modules[\\/](?!(@fluentui[\\/]react|office-ui-fabric-react|react|react-dom|dexie)[\\/]).*/,
          name: 'vendor1',
          chunks: 'initial'
        },
        vendor2: {
          test: /[\\/]node_modules[\\/]((@fluentui[\\/]react|office-ui-fabric-react|react|react-dom|dexie)[\\/]).*/,
          name: 'vendor2',
          chunks: 'initial'
        }
      }
    },
    minimizer: [
      // Conditionally include ImageMinimizerPlugin - @squoosh/lib doesn't work with Node v24+
      ...(isNode24Plus ? [] : [
        new ImageMinimizerPlugin({
          minimizer: {
            implementation: ImageMinimizerPlugin.squooshMinify,
            options: {
              encodeOptions: {
                mozjpeg: {
                  progressive: true,
                  quality: 65
                },
                // optipng.enabled: false will disable optipng
                optipng: {
                  enabled: false,
                },
                pngquant: {
                  quality: [0.65, 0.90],
                  speed: 4
                },
                gifsicle: {
                  interlaced: false,
                },
                // the webp option will enable WEBP
                webp: {
                  quality: 75
                }
              }
            }
          }
        })
      ])
    ]
  }
};