using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "XorEntityData")]
	public class XorEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Xor";
		public override dynamic Realm => Data.Realm;

		public XorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

