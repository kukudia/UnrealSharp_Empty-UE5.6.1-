// Copyright Epic Games, Inc. All Rights Reserved.
/*===========================================================================
	Generated code exported from UnrealHeaderTool.
	DO NOT modify this manually! Edit the corresponding .h files instead!
===========================================================================*/

// IWYU pragma: private, include "UCodeGameMode.h"

#ifdef UCODE_UCodeGameMode_generated_h
#error "UCodeGameMode.generated.h already included, missing '#pragma once' in UCodeGameMode.h"
#endif
#define UCODE_UCodeGameMode_generated_h

#include "UObject/ObjectMacros.h"
#include "UObject/ScriptMacros.h"

PRAGMA_DISABLE_DEPRECATION_WARNINGS

// ********** Begin Class AUCodeGameMode ***********************************************************
UCODE_API UClass* Z_Construct_UClass_AUCodeGameMode_NoRegister();

#define FID_UCode_Source_UCode_UCodeGameMode_h_15_INCLASS_NO_PURE_DECLS \
private: \
	static void StaticRegisterNativesAUCodeGameMode(); \
	friend struct Z_Construct_UClass_AUCodeGameMode_Statics; \
	static UClass* GetPrivateStaticClass(); \
	friend UCODE_API UClass* Z_Construct_UClass_AUCodeGameMode_NoRegister(); \
public: \
	DECLARE_CLASS2(AUCodeGameMode, AGameModeBase, COMPILED_IN_FLAGS(CLASS_Abstract | CLASS_Transient | CLASS_Config), CASTCLASS_None, TEXT("/Script/UCode"), Z_Construct_UClass_AUCodeGameMode_NoRegister) \
	DECLARE_SERIALIZER(AUCodeGameMode)


#define FID_UCode_Source_UCode_UCodeGameMode_h_15_ENHANCED_CONSTRUCTORS \
	/** Deleted move- and copy-constructors, should never be used */ \
	AUCodeGameMode(AUCodeGameMode&&) = delete; \
	AUCodeGameMode(const AUCodeGameMode&) = delete; \
	DECLARE_VTABLE_PTR_HELPER_CTOR(NO_API, AUCodeGameMode); \
	DEFINE_VTABLE_PTR_HELPER_CTOR_CALLER(AUCodeGameMode); \
	DEFINE_ABSTRACT_DEFAULT_CONSTRUCTOR_CALL(AUCodeGameMode) \
	NO_API virtual ~AUCodeGameMode();


#define FID_UCode_Source_UCode_UCodeGameMode_h_12_PROLOG
#define FID_UCode_Source_UCode_UCodeGameMode_h_15_GENERATED_BODY \
PRAGMA_DISABLE_DEPRECATION_WARNINGS \
public: \
	FID_UCode_Source_UCode_UCodeGameMode_h_15_INCLASS_NO_PURE_DECLS \
	FID_UCode_Source_UCode_UCodeGameMode_h_15_ENHANCED_CONSTRUCTORS \
private: \
PRAGMA_ENABLE_DEPRECATION_WARNINGS


class AUCodeGameMode;

// ********** End Class AUCodeGameMode *************************************************************

#undef CURRENT_FILE_ID
#define CURRENT_FILE_ID FID_UCode_Source_UCode_UCodeGameMode_h

PRAGMA_ENABLE_DEPRECATION_WARNINGS
