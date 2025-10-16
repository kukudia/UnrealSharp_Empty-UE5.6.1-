// Copyright Epic Games, Inc. All Rights Reserved.
/*===========================================================================
	Generated code exported from UnrealHeaderTool.
	DO NOT modify this manually! Edit the corresponding .h files instead!
===========================================================================*/

// IWYU pragma: private, include "UCodePlayerController.h"

#ifdef UCODE_UCodePlayerController_generated_h
#error "UCodePlayerController.generated.h already included, missing '#pragma once' in UCodePlayerController.h"
#endif
#define UCODE_UCodePlayerController_generated_h

#include "UObject/ObjectMacros.h"
#include "UObject/ScriptMacros.h"

PRAGMA_DISABLE_DEPRECATION_WARNINGS

// ********** Begin Class AUCodePlayerController ***************************************************
UCODE_API UClass* Z_Construct_UClass_AUCodePlayerController_NoRegister();

#define FID_UCode_Source_UCode_UCodePlayerController_h_19_INCLASS_NO_PURE_DECLS \
private: \
	static void StaticRegisterNativesAUCodePlayerController(); \
	friend struct Z_Construct_UClass_AUCodePlayerController_Statics; \
	static UClass* GetPrivateStaticClass(); \
	friend UCODE_API UClass* Z_Construct_UClass_AUCodePlayerController_NoRegister(); \
public: \
	DECLARE_CLASS2(AUCodePlayerController, APlayerController, COMPILED_IN_FLAGS(CLASS_Abstract | CLASS_Config), CASTCLASS_None, TEXT("/Script/UCode"), Z_Construct_UClass_AUCodePlayerController_NoRegister) \
	DECLARE_SERIALIZER(AUCodePlayerController)


#define FID_UCode_Source_UCode_UCodePlayerController_h_19_ENHANCED_CONSTRUCTORS \
	/** Standard constructor, called after all reflected properties have been initialized */ \
	NO_API AUCodePlayerController(const FObjectInitializer& ObjectInitializer = FObjectInitializer::Get()); \
	/** Deleted move- and copy-constructors, should never be used */ \
	AUCodePlayerController(AUCodePlayerController&&) = delete; \
	AUCodePlayerController(const AUCodePlayerController&) = delete; \
	DECLARE_VTABLE_PTR_HELPER_CTOR(NO_API, AUCodePlayerController); \
	DEFINE_VTABLE_PTR_HELPER_CTOR_CALLER(AUCodePlayerController); \
	DEFINE_ABSTRACT_DEFAULT_OBJECT_INITIALIZER_CONSTRUCTOR_CALL(AUCodePlayerController) \
	NO_API virtual ~AUCodePlayerController();


#define FID_UCode_Source_UCode_UCodePlayerController_h_16_PROLOG
#define FID_UCode_Source_UCode_UCodePlayerController_h_19_GENERATED_BODY \
PRAGMA_DISABLE_DEPRECATION_WARNINGS \
public: \
	FID_UCode_Source_UCode_UCodePlayerController_h_19_INCLASS_NO_PURE_DECLS \
	FID_UCode_Source_UCode_UCodePlayerController_h_19_ENHANCED_CONSTRUCTORS \
private: \
PRAGMA_ENABLE_DEPRECATION_WARNINGS


class AUCodePlayerController;

// ********** End Class AUCodePlayerController *****************************************************

#undef CURRENT_FILE_ID
#define CURRENT_FILE_ID FID_UCode_Source_UCode_UCodePlayerController_h

PRAGMA_ENABLE_DEPRECATION_WARNINGS
