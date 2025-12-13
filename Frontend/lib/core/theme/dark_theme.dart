import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:cars_marketplace/core/theme/app_colors.dart';
ThemeData darkTheme() {
  return ThemeData(
    scaffoldBackgroundColor: const Color(0xFF121212), // لون خلفية داكن جداً
    primaryColor: AppColors.primary,
    brightness: Brightness.dark,

    // إعدادات الـ App Bar للوضع الليلي
    appBarTheme: const AppBarTheme(
      backgroundColor: Color(0xFF121212),
      elevation: 0,
      centerTitle: true,
      iconTheme: IconThemeData(color: Colors.white),
      titleTextStyle: TextStyle(
        color: Colors.white,
        fontSize: 20,
        fontWeight: FontWeight.bold,
      ),
      systemOverlayStyle: SystemUiOverlayStyle(
        statusBarColor: Colors.transparent,
        statusBarIconBrightness: Brightness.light,
      ),
    ),

    colorScheme: const ColorScheme.dark(
      primary: AppColors.primary,
      secondary: AppColors.secondary,
      surface: Color(0xFF1E1E1E), // لون الكروت في الوضع الليلي
    ),
    
    fontFamily: 'Cairo',
  );
}