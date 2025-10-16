// Copyright Epic Games, Inc. All Rights Reserved.
/*===========================================================================
	Generated code exported from UnrealHeaderTool.
	DO NOT modify this manually! Edit the corresponding .h files instead!
===========================================================================*/

// IWYU pragma: private, include "UCodeCharacter.h"

#ifdef UCODE_UCodeCharacter_generated_h
#error "UCodeCharacter.generated.h already included, missing '#pragma once' in UCodeCharacter.h"
#endif
#define UCODE_UCodeCharacter_generated_h

#include "UObject/ObjectMacros.h"
#include "UObject/ScriptMacros.h"

PRAGMA_DISABLE_DEPRECATION_WARNINGS

// ********** Begin Class AUCodeCharacter **********************************************************
#define FID_UCode_Source_UCode_UCodeCharacter_h_24_RPC_WRAPPERS_NO_PURE_DECLS \
	DECLARE_FUNCTION(execDoJumpEnd); \
	DECLARE_FUNCTION(execDoJumpStart); \
	DECLARE_FUNCTION(execDoLook); \
	DECLARE_FUNCTION(execDoMove);


UCODE_API UClass* Z_Construct_UClass_AUCodeCharacter_NoRegister();

#define FID_UCode_Source_UCode_UCodeCharacter_h_24_INCLASS_NO_PURE_DECLS \
private: \
	static void StaticRegisterNativesAUCodeCharacter(); \
	friend struct Z_Construct_UClass_AUCodeCharacter_Statics; \
	static UClass* GetPrivateStaticClass(); \
	friend UCODE_API UClass* Z_Construct_UClass_AUCodeCharacter_NoRegister(); \
public: \
	DECLARE_CLASS2(AUCodeCharacter, ACharacter, COMPILED_IN_FLAGS(CLASS_Abstract | CLASS_Config), CASTCLASS_None, TEXT("/Script/UCode"), Z_Construct_UClass_AUCodeCharacter_NoRegister) \
	DECLARE_SERIALIZER(AUCodeCharacter)


#define FID_UCode_Source_UCode_UCodeCharacter_h_24_ENHANCED_CONSTRUCTORS \
	/** Deleted move- and copy-constructors, should never be used */ \
	AUCodeCharacter(AUCodeCharacter&&) = delete; \
	AUCodeCharacter(const AUCodeCharacter&) = delete; \
	DECLARE_VTABLE_PTR_HELPER_CTOR(NO_API, AUCodeCharacter); \
	DEFINE_VTABLE_PTR_HELPER_CTOR_CALLER(AUCodeCharacter); \
	DEFINE_ABSTRACT_DEFAULT_CONSTRUCTOR_CALL(AUCodeCharacter) \
	NO_API virtual ~AUCodeCharacter();


#define FID_UCode_Source_UCode_UCodeCharacter_h_21_PROLOG
#define FID_UCode_Source_UCode_UCodeCharacter_h_24_GENERATED_BODY \
PRAGMA_DISABLE_DEPRECATION_WARNINGS \
public: \
	FID_UCode_Source_UCode_UCodeCharacter_h_24_RPC_WRAPPERS_NO_PURE_DECLS \
	FID_UCode_Source_UCode_UCodeCharacter_h_24_INCLASS_NO_PURE_DECLS \
	FID_UCode_Source_UCode_UCodeCharacter_h_24_ENHANCED_CONSTRUCTORS \
private: \
PRAGMA_ENABLE_DEPRECATION_WARNINGS


class AUCodeCharacter;

// ********** End Class AUCodeCharacter ************************************************************

#undef CURRENT_FILE_ID
#define CURRENT_FILE_ID FID_UCode_Source_UCode_UCodeCharacter_h

PRAGMA_ENABLE_DEPRECATION_WARNINGS
