using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformEntityData")]
	public class TransformEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Transform";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Transform", Direction.Out)
			};
		}

		public TransformEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

