using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICostumeDataFilterEntityData")]
	public class UICostumeDataFilterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICostumeDataFilter";

		public UICostumeDataFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

