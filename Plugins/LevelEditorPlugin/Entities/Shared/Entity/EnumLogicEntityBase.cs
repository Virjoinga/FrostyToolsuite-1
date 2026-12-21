using LevelEditorPlugin.Library;
using FrostySdk;
using System;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "EnumLogicEntityBaseData")]
	public class EnumLogicEntityBase : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EnumLogicEntityBase";
		public override dynamic Realm => Data.Realm;

		protected Type enumType;

		public EnumLogicEntityBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			enumType = TypeLibrary.GetType(Data.TypeNameHash);
		}
	}
}
